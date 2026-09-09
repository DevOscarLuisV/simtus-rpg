import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom } from 'rxjs';


@Injectable({
  providedIn: 'root',
})
export class BotinService {

  private urlBotin = `https://localhost:7131/api/botin`;

  constructor(private http: HttpClient) {}

  async encontrarBotin(claseJugador: string): Promise<any> {
    const url = `${this.urlBotin}?clase=${claseJugador}`;
      return firstValueFrom(this.http.get<any>(url));
    }
   
}
