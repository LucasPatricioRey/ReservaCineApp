using System.ComponentModel.DataAnnotations;

namespace ReservaCine.Models
{
    public enum Genero
    {
        [Display(Name = "Acción")]
        Accion,
        [Display(Name = "Comedia")]
        Comedia,
        [Display(Name = "Drama")]
        Drama,
        [Display(Name = "Terror")]
        Terror,
        [Display(Name = "Ciencia Ficción")]
        CienciaFiccion,
        [Display(Name = "Animación")]
        Animacion,
        [Display(Name = "Romance")]
        Romance,
        [Display(Name = "Documental")]
        Documental
    }
}
