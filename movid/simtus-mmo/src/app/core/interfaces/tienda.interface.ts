export interface Tienda {
  id: number;
  nombre: string;
  tipo: string;
  rareza: string;
  precio: number;
  poder: number;
  defensa: number;
  generarVida: number;
  descripcion?: string | null;
}