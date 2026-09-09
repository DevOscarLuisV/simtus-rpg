import { ChangeDetectorRef, Component, inject, OnInit } from "@angular/core";
import { CommonModule } from "@angular/common";
import { SidenavComponent } from "../../../layout/sidenav/sidenav.component";
import { HttpClient } from "@angular/common/http";
import { finalize } from "rxjs/operators";
import {
  EncuentroEnemigo,
  ResultadoTurno,
  TurnoRequest,
} from "../../../core/interfaces/batalla.interface";
import { BatallaService } from "../../../core/services/batallaService";

@Component({
  selector: "app-batalla",
  standalone: true,
  imports: [SidenavComponent, CommonModule],
  templateUrl: "./batalla.component.html",
})
export class BatallaComponent implements OnInit {
  jugadorActual: string = "Invitado";
  vidaJugador: number = 100;

  enemigoActual: EncuentroEnemigo | null = null;
  resultadoTurno: ResultadoTurno | null = null; 

  cargando: boolean = false;
  atacando: boolean = false;
  mensajeError: string = "";

  private cdr = inject(ChangeDetectorRef);

  constructor(private batallaService: BatallaService) {}

  ngOnInit() {
    this.cargarDatosDelStorage();
  }

  cargarDatosDelStorage() {
    const datosGuardados = localStorage.getItem("usuarioDatos");
    if (datosGuardados) {
      const datos = JSON.parse(datosGuardados);
      this.jugadorActual = datos.nombre || "Invitado";
      this.vidaJugador = datos.vida !== undefined ? datos.vida : 100;
    }
  }

  guardarVidaEnStorage(nuevaVida: number) {
    const datosGuardados = localStorage.getItem("usuarioDatos");
    if (datosGuardados) {
      const datos = JSON.parse(datosGuardados);
      datos.vida = nuevaVida;
      localStorage.setItem("usuarioDatos", JSON.stringify(datos));
    }
  }

  sincronizarStorageConBackend(resultado: ResultadoTurno) {
    const datosGuardados = localStorage.getItem("usuarioDatos");
    if (datosGuardados) {
      const datos = JSON.parse(datosGuardados);

      datos.oro = (datos.oro || 0) + resultado.oroObtenido;
      datos.experiencia = (datos.experiencia || 0) + resultado.expObtenida;

      if (resultado.subioNivel) {
        datos.nivel = resultado.nuevoNivel;
        datos.experiencia_max = (datos.experiencia_max || 100) + 150;
        datos.vida = 100;

        datos.fuerza = (datos.fuerza || 0) + 2;
        datos.agilidad = (datos.agilidad || 0) + 1;
        datos.inteligencia = (datos.inteligencia || 0) + 1;
      }

      localStorage.setItem("usuarioDatos", JSON.stringify(datos));
    }
  }

  async buscarEnemigo() {
    this.cargando = true;
    this.mensajeError = "";
    this.enemigoActual = null;
    this.resultadoTurno = null;

    let nivelJugador = 1;
    const datosGuardados = localStorage.getItem("usuarioDatos");
    if (datosGuardados) {
      const datos = JSON.parse(datosGuardados);
      nivelJugador = datos.nivel || 1;
    }

   try {
      const respuesta = await this.batallaService.buscarEnemigo(nivelJugador);
      this.enemigoActual = respuesta;
      
      if (!this.enemigoActual.vida) {
        this.enemigoActual.vida = (nivelJugador * 20) + 30; 
      }
      
      if (!this.enemigoActual.ataque) {
        this.enemigoActual.ataque = (nivelJugador * 4) + 6; 
      }
      
      if (!this.enemigoActual.defensa) {
        this.enemigoActual.defensa = (nivelJugador * 2) + 2; 
      }
      
      if (!this.enemigoActual.oro) this.enemigoActual.oro = (nivelJugador * 10) + 5;
      if (!this.enemigoActual.exp) this.enemigoActual.exp = (nivelJugador * 15) + 10;

    } catch (err: any) {
      console.error("Error de conexión:", err);
      this.mensajeError = "No se pudo conectar con el servidor para buscar enemigo.";
    } finally {
      this.cargando = false;
      this.cdr.detectChanges();
    }
  }

  async atacar() {
    if (!this.enemigoActual) return;

    this.atacando = true;
    this.mensajeError = "";

    const turnoRequest: TurnoRequest = {
      nombrePersonaje: this.jugadorActual,
      enemigo: {
        nombre: this.enemigoActual.texto,
        vida: this.enemigoActual.vida,
        ataque: this.enemigoActual.ataque,
        defensa: this.enemigoActual.defensa,
      },
      oroGanado: this.enemigoActual.oro,
      expGanada: this.enemigoActual.exp,
    };

    const tiempoEspera = Math.floor(Math.random() * 2001) + 1500;

    try {
      const resultado = await this.batallaService.atacar(turnoRequest);

      this.resultadoTurno = resultado;
      this.vidaJugador = resultado.vidaRestanteJugador;
      this.guardarVidaEnStorage(this.vidaJugador);

      if (this.enemigoActual) {
        this.enemigoActual.vida = resultado.vidaRestanteEnemigo;

        if (resultado.batallaTerminada && resultado.victoria) {
          this.sincronizarStorageConBackend(resultado);
        }
      }

      setTimeout(() => {
        this.atacando = false;
        this.cdr.detectChanges();
      }, tiempoEspera);
    } catch (err: any) {
      console.error("Error en el ataque:", err);
      this.atacando = false;

      if (err.status === 404) {
        this.mensajeError =
          `Error 404: La base de datos no encontró al personaje "${this.jugadorActual}". Revisa el LocalStorage.`;
      } else {
        this.mensajeError = err.error?.error ||
          "Hubo un problema al calcular el daño del combate en el servidor.";
      }
      this.cdr.detectChanges();
    }
  }
}