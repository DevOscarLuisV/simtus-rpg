import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { SidenavComponent } from '../../../layout/sidenav/sidenav.component';
import { InventarioComponent } from '../inventario/inventario.component';

import { Personaje } from '../../../core/interfaces/personaje.interface';

@Component({
  selector: 'app-inicio',
  standalone: true,
  imports: [CommonModule, SidenavComponent, InventarioComponent],
  templateUrl: './inicio.component.html',
})
export class InicioComponent implements OnInit {
  resultadoApi: any = null;
  mensajeAleatorio: string = 'Bienvenido al mundo de Simtus RPG...';
  caminando: boolean = false;
  colorRareza: string = 'text-zinc-400'; 
  vistaActual: string = 'explorar';
  usuario: any;

  player: Personaje = {
    nombre: 'Cargando...', 
    nivel: 1,
    oro: 0,
    experiencia: 0,
    experiencia_max: 100,
    pasos: 0,
    clase: '',
    fuerza: 0,
    agilidad: 0,
    defensa: 0,
    vida: 100
  };

  constructor(
    private http: HttpClient,
    private cdr: ChangeDetectorRef
  ) {}

  ngOnInit() {
    this.cargarPartida();
    this.sincronizarConServidor();
  }

  guardarProgresoSilenciosamente = () => {
    if (this.player.nombre === 'Invitado') return;

    this.http.put('https://localhost:7131/api/personaje/guardar', this.player).subscribe({
      next: () => {},
      error: (err) => console.error("Error al auto-guardar:", err)
    });
  }

  cambiarVista(nuevaVista: string) {
    this.vistaActual = nuevaVista;
  }



  cargarPartida() {
    const datosGuardados = localStorage.getItem('usuarioDatos');
    if (datosGuardados) {
      const datosServidor = JSON.parse(datosGuardados);
      
      this.player = {
        nombre: datosServidor.nombre ?? datosServidor.Nombre ?? 'Invitado',
        nivel: datosServidor.nivel ?? datosServidor.Nivel ?? 1,
        oro: datosServidor.oro ?? datosServidor.Oro ?? 0,
        experiencia: datosServidor.experiencia ?? datosServidor.Experiencia ?? 0,
        experiencia_max: datosServidor.experiencia_max ?? datosServidor.experiencia_Max ?? datosServidor.Experiencia_Max ?? 100,
        pasos: datosServidor.pasos ?? datosServidor.Pasos ?? 0, 
        clase: datosServidor.tipo ?? datosServidor.Tipo ?? datosServidor.clase ?? 'Guerrero',      
        fuerza: datosServidor.fuerza ?? datosServidor.Fuerza ?? 0,
        agilidad: datosServidor.agilidad ?? datosServidor.Agilidad ?? 0,
        defensa: datosServidor.defensa ?? datosServidor.Defensa ?? 0,
        vida: datosServidor.vida ?? datosServidor.Vida ?? 100
      };

      this.mensajeAleatorio = `¡Partida de ${this.player.nombre} cargada! Listo para explorar.`;
      this.colorRareza = 'text-green-300';
    } else {
      this.player.nombre = 'Invitado';
      this.mensajeAleatorio = 'Jugando como invitado. El progreso no se guardará.';
    }
  }

  sincronizarConServidor() {
    if (this.player.nombre === 'Invitado' || this.player.nombre === 'Cargando...') return;

  const url = `https://localhost:7131/api/personaje/${this.player.nombre}`;

    this.http.get(url).subscribe({
      next: (datosServidor: any) => {
        const vidaReal = datosServidor.vida ?? datosServidor.Vida ?? this.player.vida;
        
        if (vidaReal > this.player.vida) {
           this.player.vida = vidaReal;
           this.mensajeAleatorio = "¡Has descansado y recuperado tus fuerzas!";
           this.colorRareza = "text-green-400 font-black";
           
           localStorage.setItem('usuarioDatos', JSON.stringify(this.player));
           this.cdr.detectChanges();
        }
      },
      error: (err) => console.warn("No se pudo sincronizar el personaje con el servidor", err)
    });
  }

darPaso() {
  if (this.player.vida <= 0) {
      this.mensajeAleatorio = 'Estás muerto... Necesitas descansar para revivir.';
      this.colorRareza = 'text-red-600 font-black'; 
      this.cdr.detectChanges();
      return; 
    }
    
  if (this.caminando || this.player.nombre.includes('Cargando')) return;

  this.caminando = true;
  this.mensajeAleatorio = 'Explorando...';
  this.colorRareza = 'text-zinc-500'; 
  this.cdr.detectChanges();

  const tiempoEspera = Math.floor(Math.random() * 2001) + 1500;
  const claseJugador = this.player.clase || 'Guerrero';
  const urlBotin = `https://localhost:7131/api/botin?clase=${claseJugador}`;

  this.http.get(urlBotin).subscribe({
    next: (datos: any) => {
      this.resultadoApi = datos;

      if (datos && datos.tipo === 'item') {
        const nombreObjeto = datos.mensaje || datos.Mensaje || datos.item || datos.Item || datos.nombre || datos.Nombre || datos.objeto;
        const rareza = datos.rareza || datos.Rareza || 'Común';

        if (nombreObjeto) {
          this.mensajeAleatorio = `Has encontrado un ${nombreObjeto} (${rareza})`;
          this.setRarezaColor(rareza);

          if (this.player.nombre !== 'Invitado') {
            this.http.post('https://localhost:7131/api/personaje/inventario/agregar', {
              personajeNombre: this.player.nombre,
              itemNombre: nombreObjeto
            }).subscribe({
              error: (err) => console.error("Error al guardar en inventario:", err)
            });
          }
        }
      } else if (datos) {
        this.mensajeAleatorio = datos.mensaje || datos.Mensaje || datos.texto || "Sigues explorando los alrededores...";
        this.colorRareza = 'text-zinc-400'; // Color normal para texto de historia
      }

      this.player.pasos += 1;
      this.player.oro += (datos?.oro ?? datos?.Oro ?? 0);
      
      const expGanada = datos?.exp ?? datos?.Exp ?? 5;
      this.player.experiencia += expGanada;
      
      if (this.player.experiencia >= this.player.experiencia_max) {
         this.player.experiencia -= this.player.experiencia_max; 
         this.player.nivel += 1;
         this.player.experiencia_max += 150;
         
         this.player.fuerza += 2;
         this.player.agilidad += 1;
         this.player.defensa += 1;
         this.player.vida = 100; 

         this.mensajeAleatorio = "¡SUBISTE DE NIVEL Y RECUPERASTE TU SALUD!";
         this.colorRareza = 'text-green-400 font-black animate-pulse';
      }

      this.cdr.detectChanges();

      if (this.player.nombre !== 'Invitado') {
         localStorage.setItem('usuarioDatos', JSON.stringify(this.player));
         this.guardarProgresoSilenciosamente();
      }

      setTimeout(() => {
        this.caminando = false;
        this.cdr.detectChanges();
      }, tiempoEspera);
    },
    error: (err) => {
      this.mensajeAleatorio = "Error de conexión al buscar botín...";
      this.colorRareza = 'text-red-500';
      this.caminando = false;
      this.cdr.detectChanges();
    }
  });
}

  private setRarezaColor(rareza: string) {
    const r = rareza.toLowerCase();
    if (r.includes('basura')) this.colorRareza = 'text-zinc-500';
    else if (r.includes('comun')) this.colorRareza = 'text-white';
    else if (r.includes('poco comun')) this.colorRareza = 'text-white';
    else if (r.includes('raro')) this.colorRareza = 'text-blue-400';
    else if (r.includes('epico')) this.colorRareza = 'text-purple-500';
    else if (r.includes('legendario')) this.colorRareza = 'text-yellow-500 drop-shadow-[0_0_5px_rgba(234,179,8,0.5)]';
    else if (r.includes('celestial')) this.colorRareza = 'text-cyan-400 drop-shadow-[0_0_5px_rgba(6,182,212,0.7)]';
    else this.colorRareza = 'text-zinc-400';
  }
}