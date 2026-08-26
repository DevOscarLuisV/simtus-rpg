export interface ItemTienda {
  nombre: string;
  tipo: string;
  rareza: string;
  precio: number;
  poder: number;
  defensa: number;
  generarVida: number;
  descripcion: string;
}

export interface AgregarItemRequest {
  personajeNombre: string;
  itemNombre: string;
}