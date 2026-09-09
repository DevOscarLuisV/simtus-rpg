import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { RegistroService } from '../../../core/services/registroService';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ FormsModule, RouterLink ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  private registroService = inject(RegistroService);
  private router = inject(Router);

  regData = { nombre: '', email: '', password: '', tipo: 'Elige una Clase' };
  cargando = false;

  async registrarUsuario() {
    if (!this.regData.nombre || !this.regData.password || this.regData.tipo === 'Elige una Clase') {
      alert("Por favor, llena todos los campos y elige una clase.");
      return;
    }

    this.cargando = true;

    const peticionBackend = {
      Nombre: this.regData.nombre,
      Password: this.regData.password,
      Clase: this.regData.tipo         
    };

    try {
      const res: any = await this.registroService.registrar(peticionBackend);
      
      alert(`¡Aventura iniciada! ${res.mensaje || 'Cuenta creada'}`);
      this.router.navigate(['/login']);

    } catch (err: any) {
      this.cargando = false;
      console.error("Error completo:", err);
      
      const mensajeError = typeof err.error === 'string' ? err.error : (err.error?.error || "Verifica los datos ingresados.");
      alert("Error al registrar: " + mensajeError);
    }
  }
}