import { ChangeDetectorRef, Component, EventEmitter, inject, Output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'app-sidenav',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './sidenav.component.html',
})
export class SidenavComponent {
  
  isOpen: boolean = false;
  
  private cdr = inject(ChangeDetectorRef); 

  @Output() opcionCambiada = new EventEmitter<string>();

  constructor(private router: Router) {}

  toggleSidebar() {
    this.isOpen = !this.isOpen;
  }

  seleccionarOpcion(opcion: string) {
    if (opcion === 'inventario') {
      this.router.navigate(['/inventario']);
      this.isOpen = false; 
    } 
    else if (opcion === 'inicio' || opcion === 'explorar') {
      this.router.navigate(['/inicio']);
      this.isOpen = false;
    } 
     else if (opcion === 'clasificatoria') {
      this.router.navigate(['/clasificatoria']);
      this.isOpen = false;
    } 
    else if (opcion === 'perfil') {
      this.router.navigate(['/perfil']);
      this.isOpen = false;
    } 
    else if (opcion === 'batalla') {
      this.router.navigate(['/batalla']);
      this.isOpen = false;
    } 
     else if (opcion === 'tienda') {
      this.router.navigate(['/tienda']);
      this.isOpen = false;
    } 
     else if (opcion === 'salir') {
      this.router.navigate(['/login']);
      this.isOpen = false;
    } 
    
    else {
      this.opcionCambiada.emit(opcion);
    }
  }

}