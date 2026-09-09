import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { Personaje } from '../interfaces/personaje.interface';

@Injectable({
  providedIn: 'root',
})
export class PersonajeService {
  
   private url = `https://localhost:7131/api`;

  constructor(private http: HttpClient) {}

  async sincronizarConServidor(nombre: string): Promise<any> {
    const url = `${this.url}/personaje/${nombre}`;
      return firstValueFrom(this.http.get<any>(url));
    }

    guardarProgreso(jugador: Personaje): Promise<any> {
    return firstValueFrom(this.http.put(`${this.url}/personaje/guardar`, jugador));
  }
}

