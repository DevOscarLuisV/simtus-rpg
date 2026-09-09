import { HttpClient } from "@angular/common/http";
import { Injectable } from "@angular/core";
import { firstValueFrom, Observable } from "rxjs";
import {
  EncuentroEnemigo,
  ResultadoTurno,
  TurnoRequest,
} from "../interfaces/batalla.interface";

@Injectable({
  providedIn: "root",
})
export class BatallaService {
  private baseUrl = "https://localhost:7131/api/Batalla";

  constructor(private http: HttpClient) {}

  async buscarEnemigo(nivelJugador: number): Promise<EncuentroEnemigo> {
    const url = `${this.baseUrl}/Enemigo?nivelJugador=${nivelJugador}`;
    return firstValueFrom(this.http.get<EncuentroEnemigo>(url));
  }

  async atacar(turno: TurnoRequest): Promise<ResultadoTurno> {
    return firstValueFrom(this.http.post<ResultadoTurno>(this.baseUrl, turno));
  }
}
