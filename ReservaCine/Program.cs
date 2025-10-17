using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace ReservaCine
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var app = Startup.InicializarApp(args); //pasamos los argumentos que son recibidos en la ejecucion.


            app.Run();
        }
    }
}
