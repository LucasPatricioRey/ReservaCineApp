using Microsoft.AspNetCore.Identity;
using ReservaCine.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ReservaCine.Models
{
    public class Persona : IdentityUser<int>
    {
        //public int Id { get; set; }


        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(50, MinimumLength = 2, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = ErrMsgs.FormatoLetras)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(50, MinimumLength = 2, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s]+$", ErrorMessage = ErrMsgs.FormatoLetras)]
        public string Apellido { get; set; }

        [Display(Name = Alias.PersonaDocumento)]
        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [RegularExpression(@"^\d{7,8}$", ErrorMessage = ErrMsgs.DniInvalido)]
        public int DNI { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(15, MinimumLength = 7, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[0-9]+$", ErrorMessage = ErrMsgs.SoloNumeros)]
        public string Telefonos { get; set; }

        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(100, MinimumLength = 5, ErrorMessage = ErrMsgs.StringLength)]
        [RegularExpression(@"^[a-zA-Z0-9\s]+$", ErrorMessage = ErrMsgs.Formato)]
        public string Direccion { get; set; }
        [Display (Name = Alias.FechaAlta)]
        [DataType(DataType.DateTime)]
        [DisplayFormat(ApplyFormatInEditMode = true, DataFormatString = " {0:yyyy/MM/dd HH:mm}")]
        public DateTime FechaAlta { get; set; } = DateTime.Now;
        [Required(ErrorMessage = ErrMsgs.Requerido)]
        [StringLength(100, MinimumLength = 5, ErrorMessage = ErrMsgs.StringLength)]
        [EmailAddress(ErrorMessage = ErrMsgs.Invalido)]
        [Display(Name = Alias.CorreoElectronico)]
        public override string  Email { 
            get { return base.Email; } 
            set { base.Email = value; } 
        }


    }
}
