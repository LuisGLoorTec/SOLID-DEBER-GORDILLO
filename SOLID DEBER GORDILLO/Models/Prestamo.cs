using SOLID_DEBER_GORDILLO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Models
{
    public class Prestamo : IOperacionBiblioteca
    {
        // L=Liskov Substitution Principle
        // Prestamo y Devolucion pueden sustituir a IOperacionBiblioteca sin romper el sistema
        public void Ejecutar(Libro libro, Usuario usuario)
        {
            if (libro.Disponible)
            {
                libro.Disponible = false;
                Console.WriteLine($"{usuario.Nombre} prestó el libro: {libro.Titulo}");
            }
            else
            {
                Console.WriteLine($"El libro {libro.Titulo} no está disponible.");
            }
        }
    }
}