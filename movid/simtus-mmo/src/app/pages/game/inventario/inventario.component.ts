import {
  ChangeDetectorRef,
  Component,
  inject,
  Input,
  OnInit,
} from "@angular/core";
import { CommonModule } from "@angular/common";
import { HttpClient } from "@angular/common/http";
import { RouterModule } from "@angular/router";
import { SidenavComponent } from "../../../layout/sidenav/sidenav.component";

import { MessageService } from "primeng/api";
import { ToastModule } from "primeng/toast";

import { Item } from "../../../core/interfaces/item.interface";

import { InventarioService } from "../../../core/services/inventarioService"; 
import { EquiparRequest, ConsumirRequest } from "../../../core/interfaces/inventario.interface"; 

@Component({
  selector: "app-inventario",
  standalone: true,
  imports: [CommonModule, RouterModule, SidenavComponent, ToastModule],
  providers: [MessageService],
  templateUrl: "./inventario.component.html",
})
export class InventarioComponent implements OnInit {
  @Input()
  nombreJugador: string | null = "";
  player: any;
  listaItems: Item[] = [];
  cargando: boolean = true;

 private inventarioService = inject(InventarioService);
  private cdr = inject(ChangeDetectorRef);
  private messageService = inject(MessageService);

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
      this.obtenerInventario();
    } else {
      this.cargando = false;
      console.warn("No hay jugador válido para mostrar el inventario.");
    }
  }

  obtenerInventario() {
    this.cargando = true;

    this.inventarioService.getInventario(this.nombreJugador!).subscribe({
        next: (items) => {
          this.listaItems = items;
          this.cargando = false;
          this.cdr.detectChanges();
        },
        error: (err: any) => {
          console.error("Error al cargar inventario", err);
          this.cargando = false;
          this.cdr.detectChanges();
        },
      });
  }

  esComida(item: any): boolean {
    const tipo = item.tipo !== undefined ? item.tipo : item.tipoObjeto;
    return tipo === 0 || String(tipo).toLowerCase() === "comida";
  }

  consumirItem(item: any, index: number) {
    if (this.esComida(item)) {
      let player = JSON.parse(localStorage.getItem("usuarioDatos") || "{}");
      player.vida = Math.min(100, player.vida + item.generarVida);
      localStorage.setItem("usuarioDatos", JSON.stringify(player));

      const payload:ConsumirRequest = {
        personajeNombre: this.nombreJugador!,
        itemId: item.id,
      };

     this.inventarioService.usarComida(payload).subscribe({
          next: () => {
            this.messageService.add({
              severity: "success",
              summary: "¡Consumido!",
              detail:
                `Has consumido ${item.itemNombre} y recuperado ${item.generarVida} HP.`,
            });

            this.obtenerInventario();
            this.cdr.detectChanges();
          },
          error: (err: any) => {
            console.error(
              "Error al consumir el ítem en la base de datos:",
              err,
            );
            this.messageService.add({
              severity: "error",
              summary: "Error",
              detail: "Hubo un error al intentar consumir el objeto.",
            });
          },
        });
    }
  }

  equiparItem(item: any) {
    const nombrePersonaje = this.player?.nombre || this.nombreJugador;

    if (!nombrePersonaje) {
      this.messageService.add({
        severity: "warn",
        summary: "Atención",
        detail: "No se ha detectado el nombre del personaje.",
      });
      return;
    }

    const request: EquiparRequest = {
      personajeNombre: nombrePersonaje!,
      itemId: item.id,
    };

  this.inventarioService.equiparItem(request).subscribe({
      next: (res: any) => {
        this.messageService.add({
          severity: "success",
          summary: "¡Objeto Equipado!",
          detail: `Te has equipado: ${item.itemNombre || item.nombre}.`,
        });

        this.obtenerInventario();

        const datosGuardados = localStorage.getItem("usuarioDatos");
        if (datosGuardados) {
          const usuarioObj = JSON.parse(datosGuardados);

          const nuevoEquipo = {
            id: item.id,
            nombre: item.itemNombre || item.nombre,
          };

          const tipoObjeto = item.tipo || item.tipoObjeto;

          if (tipoObjeto === 1) {
            usuarioObj.armaEquipada = nuevoEquipo;
          } else if (tipoObjeto === 2) {
            usuarioObj.pecheraEquipada = nuevoEquipo;
          } else if (tipoObjeto === 3) {
            usuarioObj.anilloEquipado = nuevoEquipo;
          }

          localStorage.setItem("usuarioDatos", JSON.stringify(usuarioObj));
        }
      },
      error: (err) => {
        const mensajeRechazo = err.error?.error || "Hubo un error al equipar.";

        this.messageService.add({
          severity: "error",
          summary: "Error",
          detail: `No se pudo equipar el objeto: ${mensajeRechazo}`,
        });
      },
    });
  }

  desequiparItem(item: any) {
    if (!this.nombreJugador || this.nombreJugador === "Invitado") return;

    const payload: EquiparRequest = {
      personajeNombre: this.nombreJugador!,
      itemId: item.id,
    };

   this.inventarioService.desequiparItem(payload).subscribe({
        next: () => {
          this.messageService.add({
            severity: "info",
            summary: "Objeto Desequipado",
            detail: `Has guardado ${item.itemNombre} en tu bolsa.`,
          });
          this.obtenerInventario();
        },
        error: (err: any) => {
          console.error("Error al desequipar el ítem:", err);
          this.messageService.add({
            severity: "error",
            summary: "Error",
            detail: "No se pudo desequipar el objeto.",
          });
        },
      });
  }
}
