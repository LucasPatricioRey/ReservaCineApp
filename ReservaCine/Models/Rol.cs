using Microsoft.AspNetCore.Identity;
using ReservaCine.Helpers;
using System.ComponentModel.DataAnnotations;

namespace ReservaCine.Models
{
    public class Rol : IdentityRole<int>
    {

        public Rol() : base() { }

        public Rol(string rolName) : base(rolName) { }

        [Display(Name = "Nombre")]
        public override string Name
        {
            get { return base.Name; }
            set { base.Name = value; }
        }
    }
}
