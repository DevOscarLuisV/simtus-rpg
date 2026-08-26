export interface Item {
  id: number;
  itemNombre: string;
  rareza: string;
  cantidad: number;
  poder: number;
  defensa: number;
  generarVida: number;
  equipado: boolean | number;
  tipo: string;
}

export interface ConsumirRequest {
  personajeNombre: string;
  itemNombre: string;
}