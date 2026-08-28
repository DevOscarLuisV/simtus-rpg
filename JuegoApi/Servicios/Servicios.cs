using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using System;


namespace JuegoApi.Servicios
{
    
    public class MotorDeCombate
    {
        private readonly Random _random = new Random();

        public ResultadoTurno ProcesarTurno(TurnoRequestComplete turno)
        {
            var resultado = new ResultadoTurno
            {
                VidaRestanteJugador = turno.Jugador.VidaActual,
                VidaRestanteEnemigo = turno.Enemigo.Vida,
                BatallaTerminada = false
            };

            // turno del jugador
            int ataqueTotalJugador = turno.Jugador.Fuerza + turno.Jugador.Poder;
            int danoBaseJugador = ataqueTotalJugador - turno.Enemigo.Defensa;

            // Añadimos varianza: el daño final varía entre el 85% y el 115%
            double varianzaJugador = _random.Next(85, 116) / 100.0;
            int danoFinalJugador = (int)Math.Max(1, Math.Round(danoBaseJugador * varianzaJugador)); // Mínimo 1 de daño

            // Probabilidad de golpe crítico (7%)
            bool esCritico = _random.Next(1, 101) <= 7;
            if (esCritico)
            {
                danoFinalJugador *= 2;
            }

            // Restamos el daño al enemigo
            resultado.VidaRestanteEnemigo -= danoFinalJugador;

            // Comprobamos si el enemigo murió
            if (resultado.VidaRestanteEnemigo <= 0)
            {
                resultado.VidaRestanteEnemigo = 0;
                resultado.BatallaTerminada = true;
                resultado.Victoria = true;
                resultado.Mensaje = esCritico ?
                    $"¡CRÍTICO! Has infligido {danoFinalJugador} de daño y aniquilado al {turno.Enemigo.Nombre}." :
                    $"Has infligido {danoFinalJugador} de daño y derrotado al {turno.Enemigo.Nombre}.";

                return resultado; // Salimos de la función temprano, el enemigo no contraataca
            }

            // --- 2. TURNO DEL ENEMIGO (El Contraataque) ---
            int danoBaseEnemigo = turno.Enemigo.Ataque - turno.Jugador.Defensa;
            double varianzaEnemigo = _random.Next(85, 116) / 100.0;
            int danoFinalEnemigo = (int)Math.Max(10, Math.Round(danoBaseEnemigo * varianzaEnemigo));

            resultado.VidaRestanteJugador -= danoFinalEnemigo;

            // Comprobamos si el jugador murió
            if (resultado.VidaRestanteJugador <= 0)
            {
                resultado.VidaRestanteJugador = 0;
                resultado.BatallaTerminada = true;
                resultado.Victoria = false;
                resultado.Mensaje = $"Hiciste {danoFinalJugador} de daño, pero el {turno.Enemigo.Nombre} contraatacó con {danoFinalEnemigo} fatales. Has caído en batalla.";
                return resultado;
            }

            // --- 3. AMBOS SOBREVIVEN ---
            string msgCritico = esCritico ? "¡CRÍTICO! " : "";
            resultado.Mensaje = $"{msgCritico}Atacas por {danoFinalJugador} de daño. El {turno.Enemigo.Nombre} contraataca por {danoFinalEnemigo} de daño.";

            return resultado;
        }

    }
}