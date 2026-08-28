import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";
import { EquiparRequest, ConsumirRequest } from "../interfaces/inventario.interface";
import { Item } from "../interfaces/item.interface";

@Injectable({
  providedIn: "root",
})
export class InventarioService {
  private baseUrl = "https://localhost:7131/api/personaje";

  constructor(private http: HttpClient) {}

  getInventario(nombreJugador: string): Observable<Item[]> {
    const url = `${this.baseUrl}/inventario/${nombreJugador}`;

    return this.http.get<Item[]>(url);
  }

  usarComida(consumible: ConsumirRequest): Observable<ConsumirRequest> {
    const url = `${this.baseUrl}/inventario/comida`;

    return this.http.post<ConsumirRequest>(url, consumible);
  }

  equiparItem(datosEquipar: EquiparRequest): Observable<EquiparRequest> {
    const url = `${this.baseUrl}/inventario/equipar`;

    return this.http.post<EquiparRequest>(url, datosEquipar);
  }

  desequiparItem(datosEquipar: EquiparRequest): Observable<EquiparRequest> {
    const url = `${this.baseUrl}/inventario/desequipar`;

    return this.http.post<EquiparRequest>(url, datosEquipar);
  }
}
