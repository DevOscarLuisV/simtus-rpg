export interface Equipamiento {
  id: number;
  nombre: string;
  tipo: string;
  ataque?: number;
  defensa?: number;
  efectoMagico?: number;
}

export interface UsuarioPerfil {
  nombre: string;
  nivel: number;
  vida: number;
  exp: number;
  oro: number;
  fuerza: number;
  defensa: number;
  armaEquipada?: Equipamiento | null;
  pecheraEquipada?: Equipamiento | null;
  anilloEquipado?: Equipamiento | null;
}