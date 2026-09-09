import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { Tienda } from '../interfaces/tienda.interface'

@Injectable({
  providedIn: 'root'
})
export class TiendaService {

  private apiUrl = 'https://localhost:7131/api/Tienda'; 

  constructor(private http: HttpClient) { }

  async getArticulosTienda(): Promise<Tienda[]> {
   return firstValueFrom(this.http.get<Tienda[]>(`${this.apiUrl}/articulos`));
  }

  async comprarArticulo(payload: { personajeNombre: string; itemId: number }): Promise<any> {
    return firstValueFrom(this.http.post(`${this.apiUrl}/comprar`, payload));
  }

  async reclamarManzanaGratis(nombre: string): Promise<any> {
  const url = `${this.apiUrl}/reclamar-manzana/${nombre}`;
  return firstValueFrom(this.http.post<any>(url, {}));
}
}