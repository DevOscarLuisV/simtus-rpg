import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class ClasificacionServices {

  private url = `https://localhost:7131/api`;

  constructor(private http: HttpClient) {}

 async obtenerClasificacion(): Promise<any[]> {
    const url = `${this.url}/Personaje/Clasificacion`;
  return firstValueFrom(this.http.get<any[]>(url));
}
   
}
