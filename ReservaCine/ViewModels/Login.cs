using ReservaCine.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ReservaCine.ViewModels
{
    public class Login
    {
        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [EmailAddress(ErrorMessage = ErrMsgs.Invalido)]
        [Display(Name = Alias.CorreoElectronico)]
        public string Email { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [DataType(DataType.Password)]
        [Display(Name = Alias.password)]
        public string Password { get; set; }

        public bool Recordame { get; set; }
    }
}
