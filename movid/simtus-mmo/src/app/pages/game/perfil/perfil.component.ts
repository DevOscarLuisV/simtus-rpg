import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule, Router } from '@angular/router';
import { HttpClient } from '@angular/common/http';
import { SidenavComponent } from '../../../layout/sidenav/sidenav.component';
import { Equipamiento, UsuarioPerfil } from '../../../core/interfaces/perfil.interface';

@Component({
  selector: 'app-perfil',
  standalone: true,
  imports: [CommonModule, RouterModule, SidenavComponent],
  templateUrl: './perfil.component.html'
})
export class PerfilComponent implements OnInit {
  usuario: Partial<UsuarioPerfil> = {};
  cargando: boolean = true;
  
  private http = inject(HttpClient);
  private router = inject(Router);

  ngOnInit() {
    this.cargarDatosUsuario();
  }

  cargarDatosUsuario() {
    const datos = localStorage.getItem('usuarioDatos');
    
    if (datos) {
      const usuarioParseado = JSON.parse(datos);
      
      this.usuario = {
        ...usuarioParseado,

        // exp: usuarioParseado.exp || 0,
        oro: usuarioParseado.oro || 0,
        vida: usuarioParseado.vida || 0,
        nivel: usuarioParseado.nivel || 1,
        
        armaEquipada: usuarioParseado.armaEquipada || null,
        pecheraEquipada: usuarioParseado.pecheraEquipada || null,
        anilloEquipado: usuarioParseado.anilloEquipado || null
      };
      
      this.cargando = false;
    } else {
      console.warn("No hay datos de usuario, redirigiendo al login...");
      this.router.navigate(['/login']);
    }
  }

  cerrarSesion() {
    localStorage.removeItem('usuarioDatos');
    this.router.navigate(['/login']);
  }
}