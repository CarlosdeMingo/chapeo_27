// Descripción: patrón Strategy. Contrato común para cualquier "fuente de disparos" (jugador humano o IA).

using System;
using System.Collections.Generic;

/// <summary>
/// Fuente de disparos de un equipo (patrón Strategy). El turno no sabe si dispara una persona o la IA:
/// solo pide un disparo y espera a que le llegue un ShotCommand.
/// </summary>
public interface IShotProvider
{
    /// <summary>
    /// Empieza el turno: a partir de ahora el proveedor puede elegir una chapa y disparar.
    /// </summary>
    /// <param name="team">Chapas que se pueden disparar en este turno.</param>
    /// <param name="onShotReady">Función a la que se llama una sola vez con el disparo elegido.</param>
    void BeginTurn(List<Chapa> team, Action<ShotCommand> onShotReady);

    /// <summary>
    /// Cancela el turno en curso (por ejemplo, si se agota el tiempo).
    /// </summary>
    void CancelTurn();
}