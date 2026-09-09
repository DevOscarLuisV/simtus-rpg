export interface EquiparRequest {
  personajeNombre: string;
  itemId: string; 
  ranura?: string;    
}

export interface ConsumirRequest {
  personajeNombre: string;
  itemId: string;
}

export interface AgregarItemRequest {
  personajeNombre: string;
  itemNombre: string;
}