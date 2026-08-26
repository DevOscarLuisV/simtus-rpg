import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { Observable } from "rxjs";

@Injectable({
  providedIn: "root",
})
export class Inventario {
  private inventarioApi = "https://localhost:7131/api/personaje/inventario/${this.nombreJugador}";
  private comidaApi = "https://localhost:7131/api/personaje/comida";
  private equipaApi = "https://localhost:7131/api/personaje/inventario/equipar";
  private desequiparApi = "https://localhost:7131/api/personaje/desequipar";

  constructor(private http: HttpClient) {}

  public getData(): Observable<any> {
    return this.http.get<any>(this.inventarioApi)
  }
}
