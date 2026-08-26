import { Component, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { SidenavComponent } from '../../../layout/sidenav/sidenav.component';
import { ItemTienda, AgregarItemRequest} from '../../../core/interfaces/tienda.interface';

@Component({
  selector: 'app-tienda',
  standalone: true,
  imports: [CommonModule, SidenavComponent],
  templateUrl: './tienda.component.html'
})
export class TiendaComponent implements OnInit {
  private http = inject(HttpClient);
  private cdr = inject(ChangeDetectorRef);

  jugadorActual: any = null;
  mensajeTienda: string = 'Bienvenido a mi tienda, viajero. ¿Qué buscas hoy?';
  colorMensaje: string = 'text-zinc-400';
  procesandoCompra: boolean = false;

  itemsEnVenta: ItemTienda[] = [
    { nombre: 'Poción Menor', tipo: 'Consumible', rareza: 'Común', precio: 50, poder: 0, defensa: 0, generarVida: 30, descripcion: 'Recupera 30 de vida instantáneamente.' },
    { nombre: 'Espada de Hierro', tipo: 'Arma', rareza: 'Poco Común', precio: 150, poder: 10, defensa: 0, generarVida: 0, descripcion: 'Una espada básica pero confiable.' },
    { nombre: 'Escudo de Madera', tipo: 'Defensa', rareza: 'Común', precio: 100, poder: 0, defensa: 5, generarVida: 0, descripcion: 'Útil para detener ataques débiles.' },
    { nombre: 'Amuleto del Lobo', tipo: 'Accesorio', rareza: 'Épico', precio: 500, poder: 15, defensa: 10, generarVida: 0, descripcion: 'Otorga el poder de la bestia a quien lo porta.' }
  ];

  ngOnInit() {
    this.cargarDatosUsuario();
  }

  cargarDatosUsuario() {
    const datosGuardados = localStorage.getItem('usuarioDatos');
    if (datosGuardados) {
      this.jugadorActual = JSON.parse(datosGuardados);
      if (this.jugadorActual.oro === undefined) this.jugadorActual.oro = 0;
    }
  }

  comprarItem(item: ItemTienda) {
    if (!this.jugadorActual || this.procesandoCompra) return;

    if (this.jugadorActual.oro < item.precio) {
      this.mostrarMensaje(`No tienes suficiente oro para comprar ${item.nombre}.`, 'text-red-500');
      return;
    }

    this.procesandoCompra = true;
    this.mostrarMensaje(`Comprando ${item.nombre}...`, 'text-yellow-400');

    const request: AgregarItemRequest = {
      personajeNombre: this.jugadorActual.nombre,
      itemNombre: item.nombre
    };

  
    //ESTO ESTA MAL TIENES QUE CREAR UNA CLASE O CARPETA SERVICIO BUSCA EN YOUTUBE Llamamos al endpoint que ya tienes en InventarioController
    this.http.post('https://localhost:7131/api/personaje/inventario/agregar', request)
      .subscribe({
        next: () => {
          this.jugadorActual.oro -= item.precio;
          localStorage.setItem('usuarioDatos', JSON.stringify(this.jugadorActual));
          
          this.mostrarMensaje(`¡Has comprado ${item.nombre} con éxito!`, 'text-green-500');
          this.procesandoCompra = false;
          this.cdr.detectChanges();
        },
        error: (err) => {
          this.mostrarMensaje(err.error?.error || 'Hubo un error al guardar el objeto en el servidor.', 'text-red-500');
          this.procesandoCompra = false;
          this.cdr.detectChanges();
        }
      });
  }

  mostrarMensaje(texto: string, color: string) {
    this.mensajeTienda = texto;
    this.colorMensaje = color;
  }
}