using System;
using System.Collections.Generic;

namespace ReservaCine.Models
{
    public class Empleado : Persona
    {
        private static int contadorLegajo = 1000;
        public int Legajo { get; private set; }

        public Empleado()
        {
            Legajo = contadorLegajo;
            contadorLegajo++;
        }
    }
}
