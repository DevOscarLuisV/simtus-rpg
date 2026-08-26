import { Component, Input, OnInit, inject, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { SidenavComponent } from '../../../layout/sidenav/sidenav.component';
import { HttpClient } from '@angular/common/http';

import { Personaje } from '../../../core/interfaces/personaje.interface';

@Component({
  selector: 'app-clasificatoria',
  standalone: true,
  imports: [CommonModule, RouterModule, SidenavComponent],
  templateUrl: './clasificatoria.component.html'
})


export class clasificatoriaComponent implements OnInit {
  private http = inject(HttpClient); 
  private apiUrl = 'https://localhost:7131/api/personaje';
  private cdr = inject(ChangeDetectorRef); 

    players: Personaje[] = [];

  ngOnInit() {
    this.cargarTodos();
  }

  cargarTodos() {
   this.http.get<Personaje[]>(`${this.apiUrl}/todos`).subscribe({
      next: (datosServidor) => {
        // 3. Asignamos la lista completa a nuestra variable
        this.players = datosServidor.sort((a, b) => b.nivel - a.nivel);
        this.cdr.detectChanges();     
      },
      error: (error) => {
        console.error('Error al conectar con el servidor:', error);
        this.cdr.detectChanges();
      }
    });
  }
}