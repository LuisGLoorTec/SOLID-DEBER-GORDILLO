using SOLID_DEBER_GORDILLO.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Interface
{
    // O=Open/Closed Principle
    // La clase Biblioteca está cerrada a modificaciones pero abierta a extensiones
    public interface IOperacionBiblioteca
    {
        void Ejecutar(Libro libro, Usuario usuario);
    }

}
