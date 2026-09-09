import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from "@angular/router";
import { LoginService } from '../../../core/services/login.services';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html',
})
export class LoginComponent {
  private loginService = inject(LoginService);
  private router = inject(Router);

  loginData = { nombre: '', password: '' };
  cargando = false; 

  entrarAlJuego() {
    if (!this.loginData.nombre || !this.loginData.password) {
      alert("Por favor, llena todos los campos.");
      return;
    }

    this.cargando = true;

    this.loginService.login(this.loginData).subscribe({
      next: (res: any) => {
        localStorage.setItem('usuarioDatos', JSON.stringify(res));
        localStorage.setItem('nombreJugador', res.nombre);
        this.router.navigate(['/inicio']);
      },
      error: (err) => {
        this.cargando = false;
        alert("Error: Datos incorrectos");
      }
    });
  }
}