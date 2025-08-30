using SOLID_DEBER_GORDILLO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Models
{
    // L=Liskov Substitution Principle
    // Prestamo y Devolucion pueden sustituir a IOperacionBiblioteca sin romper el sistema
    public class Devolucion : IOperacionBiblioteca
    {
        public void Ejecutar(Libro libro, Usuario usuario)
        {
            libro.Disponible = true;
            Console.WriteLine($"{usuario.Nombre} devolvió el libro: {libro.Titulo}");
        }
    }
}
