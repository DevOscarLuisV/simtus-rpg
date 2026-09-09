import { Component, Input, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SidenavComponent } from '../../../layout/sidenav/sidenav.component';
import { HttpClient } from '@angular/common/http';

import { Personaje } from '../../../core/interfaces/personaje.interface';
import { ClasificacionServices } from '../../../core/services/casificacion.services';

@Component({
  selector: 'app-clasificatoria',
  standalone: true,
  imports: [CommonModule, RouterModule, SidenavComponent],
  templateUrl: './clasificatoria.component.html'
})


export class clasificatoriaComponent implements OnInit {
  private http = inject(HttpClient); 
  // private apiUrl = 'https://localhost:7131/api/personaje';
  private cdr = inject(ChangeDetectorRef); 

    players: Personaje[] = [];

    constructor(private clasificacionServices: ClasificacionServices) {}

  ngOnInit() {
    this.cargarTodos();
  }

  async cargarTodos() {
    try {
      this.players = await this.clasificacionServices.obtenerClasificacion();
      this.cdr.detectChanges();    
    } catch (error) {
      console.error('Error al conectar con el servidor:', error);
      this.cdr.detectChanges();
    }
  }
}