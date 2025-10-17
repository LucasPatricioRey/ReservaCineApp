using ReservaCine.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ReservaCine.Models
{
    public class Pelicula
    {
        public int Id { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(100, MinimumLength = 2, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = ErrMsgs.Formato)]
        public string Titulo { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(500, MinimumLength = 5, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = ErrMsgs.Formato)]
        public string Descripcion { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [Display(Name = Alias.FechaLanzamiento)]
        public DateOnly FechaLanzamiento { get; set; }
        public string Foto { get; set; } = "sin-imagen.png";

        public List<Funcion> Funciones { get; set; } = new List<Funcion>();

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        public Genero Genero { get; set; }
    }
}
