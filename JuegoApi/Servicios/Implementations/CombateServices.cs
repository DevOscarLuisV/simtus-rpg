using System;
using JuegoApi.DTOs.Requests;
using JuegoApi.DTOs.Response;
using JuegoApi.Servicios.Interfaces;

namespace JuegoApi.Servicios.Implementations
{
    public class CombateServices : ICombateServices
    {
        private readonly Random _random = new Random();

        public ResultadoTurnoResponse ProcesarTurno(TurnoRequestComplete turno)
        {
            var resultado = new ResultadoTurnoResponse
            {
                VidaRestanteJugador = turno.Jugador.VidaActual,
                VidaRestanteEnemigo = turno.Enemigo.Vida,
                BatallaTerminada = false
            };

            int ataqueTotalJugador = turno.Jugador.Fuerza + turno.Jugador.Poder;
            int danoBaseJugador = ataqueTotalJugador - turno.Enemigo.Defensa;

            double varianzaJugador = _random.Next(85, 116) / 100.0;
            int danoFinalJugador = (int)Math.Max(1, Math.Round(danoBaseJugador * varianzaJugador)); 

            bool esCritico = _random.Next(1, 101) <= 7;
            if (esCritico)
            {
                danoFinalJugador *= 2;
            }

            resultado.VidaRestanteEnemigo -= danoFinalJugador;

            if (resultado.VidaRestanteEnemigo <= 0)
            {
                resultado.VidaRestanteEnemigo = 0;
                resultado.BatallaTerminada = true;
                resultado.Victoria = true;
                resultado.Mensaje = esCritico ?
                    $"¡CRÍTICO! Has infligido {danoFinalJugador} de daño y aniquilado al {turno.Enemigo.Nombre}." :
                    $"Has infligido {danoFinalJugador} de daño y derrotado al {turno.Enemigo.Nombre}.";

                return resultado;
            }

            int danoBaseEnemigo = turno.Enemigo.Ataque - turno.Jugador.Defensa;
            double varianzaEnemigo = _random.Next(85, 116) / 100.0;
            int danoFinalEnemigo = (int)Math.Max(10, Math.Round(danoBaseEnemigo * varianzaEnemigo));

            resultado.VidaRestanteJugador -= danoFinalEnemigo;

            if (resultado.VidaRestanteJugador <= 0)
            {
                resultado.VidaRestanteJugador = 0;
                resultado.BatallaTerminada = true;
                resultado.Victoria = false;
                resultado.Mensaje = $"Hiciste {danoFinalJugador} de daño, pero el {turno.Enemigo.Nombre} contraatacó con {danoFinalEnemigo} fatales. Has caído en batalla.";
                return resultado;
            }

            string msgCritico = esCritico ? "¡CRÍTICO! " : "";
            resultado.Mensaje = $"{msgCritico}Atacas por {danoFinalJugador} de daño. El {turno.Enemigo.Nombre} contraataca por {danoFinalEnemigo} de daño.";

            return resultado;
        }
    }
}