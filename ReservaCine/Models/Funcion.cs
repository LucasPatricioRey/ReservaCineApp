using ReservaCine.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReservaCine.Models
{
    public class Funcion
    {
        public int Id { get; set; }

        
        [DataType(DataType.Date)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = "{0:yyyy/MM/dd}")]
        public DateTime Fecha { get; set; }


        [DataType(DataType.Time)]
        public TimeOnly Hora { get; set; }



        [NotMapped]
        public string Descripcion
        {
            get
            {
                return $"{Pelicula?.Titulo} - {Fecha:yyyy/MM/dd} {Hora:HH:mm}";
            }
        }
        public int ButacasDisponibles { 
            get {
                int disponibles = 0;
                if (Sala != null) {
                    int ocupadas = 0;
                    if (Reservas != null) {
                        int i = 0;
                        while (i < Reservas.Count)
                        {
                            if (Reservas[i].Activa) {
                                ocupadas += Reservas[i].CantidadButacas;
                            }
                            i++;
                        }
                    }
                    disponibles = Sala.CapacidadButacas - ocupadas;
                }
                return disponibles;
            }
        }
        public bool Confirmada { get; set; }

        [Display(Name = Alias.PeliculaId)]
        public int PeliculaId { get; set; }
        public Pelicula Pelicula { get; set; }
        public List<Reserva> Reservas { get; set; } = new List<Reserva>();

        [Display(Name = Alias.SalaId)]
        public int SalaId { get; set; }
        public Sala Sala { get; set; }
    }
}
