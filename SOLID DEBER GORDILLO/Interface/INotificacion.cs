using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Interface
{
    // I = Interface Segregation Principle
    // En vez de una sola interfaz gigante, usamos varias pequeñas
    public interface INotificacion
    {
        void Enviar(string mensaje);
    }
}
