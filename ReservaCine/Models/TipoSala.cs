using ReservaCine.Helpers;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReservaCine.Models
{
    public class TipoSala
    {public int Id { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(50, MinimumLength = 2, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = ErrMsgs.Formato)]
        public string Nombre { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = ErrMsgs.RangeMax)]
        public decimal Precio { get; set; }
        public List<Funcion> Funciones { get; set; } = new List<Funcion>();
    }
}
