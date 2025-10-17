using System;
using System.Collections.Generic;

namespace ReservaCine.Models
{
    public class Cliente : Persona
    {

        public List<Reserva> Reservas { get; set; } = new List<Reserva>();


    }
}
