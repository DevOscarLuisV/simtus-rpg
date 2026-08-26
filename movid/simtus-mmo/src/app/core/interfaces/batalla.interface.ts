export interface PersonajeRequest {
  fuerza: number;
  poder: number;
  vidaActual: number;
  defensa: number;
}

export interface TurnoRequest {
  nombrePersonaje: string;
  enemigo: {
    nombre: string;
    vida: number;
    ataque: number;
    defensa: number;
  };
  oroGanado: number;
  expGanada: number;
}

export interface EncuentroEnemigo {
  tipo: string;
  texto: string;
  exp: number;
  oro: number;
  vida: number;     
  ataque: number;
  defensa: number;
}

export interface ResultadoTurno {
  vidaRestanteEnemigo: number;
  vidaRestanteJugador: number;
  mensaje: string;
  batallaTerminada: boolean;
  victoria: boolean;
  danioAlEnemigo: number;
  danioAlJugador: number;
  esquivoAtaque: boolean;
  subioNivel: boolean;
  nuevoNivel: number;
  oroObtenido: number;
  expObtenida: number;
}