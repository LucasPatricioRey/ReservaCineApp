using ReservaCine.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReservaCine.Models
{
    public class Sala
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = ErrMsgs.RangeMax)]
        public int Numero { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = ErrMsgs.RangeMax)]
        [Display(Name = Alias.CapacidadButacas)]
        public int CapacidadButacas { get; set; }


        public int TipoSalaId { get; set; }

        [Display(Name = Alias.TipoSala)]
        public TipoSala TipoSala { get; set; }

        public List<Funcion> Funciones { get; set; } = new List<Funcion>();
    }
}   
