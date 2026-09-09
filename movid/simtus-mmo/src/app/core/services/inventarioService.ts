import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import { EquiparRequest, ConsumirRequest } from "../interfaces/inventario.interface";
import { Item } from "../interfaces/item.interface";

@Injectable({
  providedIn: "root",
})
export class InventarioService {
  private baseUrl = "https://localhost:7131/api/personaje";

  constructor(private http: HttpClient) {}

  async agregarInventario(personajeNombre: string, itemNombre: string): Promise<any> {
    const url = `${this.baseUrl}/inventario/agregar`;
    
    const payload = {
      personajeNombre: personajeNombre,
      itemNombre: itemNombre
    };

    return firstValueFrom(this.http.post(url, payload));
  }

  async getInventario(nombreJugador: string): Promise<Item[]> {
    const url = `${this.baseUrl}/inventario/${nombreJugador}`;

    return firstValueFrom(this.http.get<Item[]>(url));
  }

  async usarComida(consumible: ConsumirRequest): Promise<ConsumirRequest> {
    const url = `${this.baseUrl}/comida`;

    return firstValueFrom(this.http.post<ConsumirRequest>(url, consumible));
  }

  async equiparItem(datosEquipar: EquiparRequest): Promise<EquiparRequest> {
    const url = `${this.baseUrl}/inventario/equipar`;

    return firstValueFrom(this.http.post<EquiparRequest>(url, datosEquipar));
  }

  async desequiparItem(datosEquipar: EquiparRequest): Promise<EquiparRequest> {
    const url = `${this.baseUrl}/inventario/desequipar`;

    return firstValueFrom(this.http.post<EquiparRequest>(url, datosEquipar));
  }
}
