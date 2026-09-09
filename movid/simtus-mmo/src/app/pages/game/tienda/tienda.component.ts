import {
  ChangeDetectorRef,
  Component,
  inject,
  Input,
  OnInit,
} from "@angular/core";
import { CommonModule } from "@angular/common";
import { RouterModule } from "@angular/router";
import { SidenavComponent } from "../../../layout/sidenav/sidenav.component";

import { MessageService } from "primeng/api";
import { ToastModule } from "primeng/toast";

import { Tienda } from "../../../core/interfaces/tienda.interface";
import { TiendaService } from "../../../core/services/tiendaService";
import { PersonajeService } from "../../../core/services/personajeService";

@Component({
  selector: "app-tienda",
  standalone: true,
  imports: [CommonModule, RouterModule, SidenavComponent, ToastModule],
  providers: [MessageService],
  templateUrl: "./tienda.component.html",
})
export class TiendaComponent implements OnInit {
  @Input()
  nombreJugador: string | null = "";
  articulos: Tienda[] = [];
  cargando: boolean = true;

  private tiendaService = inject(TiendaService);
  private cdr = inject(ChangeDetectorRef);

  constructor(
    private personajeService: PersonajeService, 
    private messageService: MessageService
  ) {}

  ngOnInit() {
    if (!this.nombreJugador) {
      const datosGuardados = localStorage.getItem("usuarioDatos");
      if (datosGuardados) {
        const usuario = JSON.parse(datosGuardados);
        this.nombreJugador = usuario.nombre;
      }
    }

    if (
      this.nombreJugador && this.nombreJugador !== "Cargando..." &&
      this.nombreJugador !== "Invitado"
    ) {
      this.obtenerArticulos();
    } else {
      this.cargando = false;
      console.warn("No hay jugador válido para mostrar la tienda.");
    }
  }

  async obtenerArticulos() {
    this.cargando = true;
    try {
      this.articulos = await this.tiendaService.getArticulosTienda();
    } catch (err: any) {
      console.error("Error al cargar la tienda", err);
      this.messageService.add({
        severity: "error",
        summary: "Error",
        detail: "No se pudieron cargar los artículos de la tienda.",
      });
    } finally {
      this.cargando = false;
      this.cdr.detectChanges();
    }
  }

  async comprarItem(item: Tienda) {
    if (!this.nombreJugador || this.nombreJugador === "Invitado") {
      this.messageService.add({
        severity: "warn",
        summary: "Atención",
        detail: "Debes iniciar sesión con un personaje para comprar.",
      });
      return;
    }

    try {
      const payload = {
        personajeNombre: this.nombreJugador,
        itemId: item.id,
        itemNombre: item.nombre
      };

      await this.tiendaService.comprarArticulo(payload);

      this.messageService.add({
        severity: "success",
        summary: "¡Compra Exitosa!",
        detail: `Has adquirido ${item.nombre} por ${item.precio.toLocaleString('es-CO')} monedas.`,
      });

      this.cdr.detectChanges();
    } catch (err: any) {
      console.error("Error al comprar el ítem:", err);
      const mensajeRechazo = err.error?.error || err.error || "No se pudo completar la compra.";
      
      this.messageService.add({
        severity: "error",
        summary: "Error de Compra",
        detail: mensajeRechazo,
      });
    }
  }

 async reclamarManzana() {
    if (!this.nombreJugador || this.nombreJugador === "Invitado") {
      this.messageService.add({
        severity: "warn",
        summary: "Atención",
        detail: "Debes iniciar sesión con un personaje para reclamar la manzana.",
      });
      return;
    }

    try {
      const respuesta = await this.tiendaService.reclamarManzanaGratis(this.nombreJugador);

      this.messageService.add({
        severity: "success",
        summary: "¡Manzana Obtenida!",
        detail: "¡Has reclamado tu manzana gratis!",
      });

      this.cdr.detectChanges();
    } catch (err: any) {
      console.error("Error al reclamar la manzana:", err);
      const mensajeError = err.error?.error || err.error?.Mensaje || "Aún no puedes reclamar la manzana. Vuelve más tarde.";

      this.messageService.add({
        severity: "warn",
        summary: "Aún no",
        detail: mensajeError,
      });
    }
  }
}