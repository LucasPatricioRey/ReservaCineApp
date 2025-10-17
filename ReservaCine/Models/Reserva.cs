using ReservaCine.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace ReservaCine.Models
{
    public class Reserva
    {
        
        public int Id { get; set; }

        public bool Activa { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = ErrMsgs.RangeMax)]
        [Display(Name = Alias.CantidadButacas)]
        public int CantidadButacas { get; set; }

        public int ClienteId { get; set; }
        public Cliente Cliente { get; set; }

        [Display(Name = Alias.FechaAltaReserva)]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd HH:mm}")]
        public DateTime FechaAlta { get; set; } = DateTime.Now;

        public int FuncionId { get; set; }
        public Funcion Funcion { get; set; }
    }
}
