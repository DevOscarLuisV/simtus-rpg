import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs'; // <-- Importar esto

@Injectable({ providedIn: 'root' })
export class RegistroService {
  private http = inject(HttpClient);

  registrar(datos: any): Promise<any> {
    const peticion$ = this.http.post('https://localhost:7131/api/personaje/registrar', datos);
    return firstValueFrom(peticion$);
  }
}