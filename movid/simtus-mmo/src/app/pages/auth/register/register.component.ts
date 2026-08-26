import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [ FormsModule, RouterLink ],
  templateUrl: './register.component.html',
})
export class RegisterComponent {

  constructor(private http: HttpClient, private router: Router) {}

  regData = { nombre: '', email: '', password: '', tipo: 'Elige una Clase' };

  registrarUsuario() {
   const peticionBackend = {
    Nombre: this.regData.nombre,
    Password: this.regData.password,
    Clase: this.regData.tipo         
  };

    const urlApi = 'https://localhost:7131/api/personaje/registrar';

  this.http.post(urlApi, peticionBackend).subscribe({
    next: (res: any) => {
      alert(`¡Aventura iniciada! ${res.mensaje || 'Cuenta creada'}`);
      this.router.navigate(['/login']);
    },
    error: (err) => {
      console.error("Error completo:", err);
      const mensajeError = typeof err.error === 'string' ? err.error : (err.error?.error || "Verifica los datos ingresados.");
      alert("Error al registrar: " + mensajeError);
    }
  });
  }
}