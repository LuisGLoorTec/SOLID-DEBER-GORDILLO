using SOLID_DEBER_GORDILLO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Models
{
    public class NotificacionEmail : INotificacion
    {
        public void Enviar(string mensaje)
        {
            Console.WriteLine($" Email enviado: {mensaje}");
        }
    }
}
