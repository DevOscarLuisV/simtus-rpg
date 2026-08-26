import { HttpClient } from '@angular/common/http';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from "@angular/router";

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './login.component.html',
})
export class LoginComponent {

  loginData = { nombre: '', password: '' };

  constructor(private http: HttpClient, private router: Router) {}

  entrarAlJuego() {
    this.http.post('https://localhost:7131/api/personaje/login', this.loginData)
      .subscribe({
        next: (res: any) => {
          localStorage.setItem('usuarioDatos', JSON.stringify(res));
          
          localStorage.setItem('nombreJugador', res.nombre);
          
          this.router.navigate(['/inicio']);
        },
        error: (err) => {
          alert("Error: Datos incorrectos");
        }
      });
  }
}