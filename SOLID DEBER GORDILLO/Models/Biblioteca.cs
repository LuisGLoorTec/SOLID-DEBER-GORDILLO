using SOLID_DEBER_GORDILLO.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Models
{
    // D = Dependency Inversion Principle
    // Biblioteca depende de abstracciones (INotificacion), no de implementaciones concretas
    public class Biblioteca
    {
        private readonly INotificacion _notificacion;
        private readonly List<Libro> _libros = new List<Libro>();

        public Biblioteca(INotificacion notificacion)
        {
            _notificacion = notificacion;
        }

        public void AgregarLibro(Libro libro) => _libros.Add(libro);

        public void ProcesarOperacion(IOperacionBiblioteca operacion, Libro libro, Usuario usuario)
        {
            operacion.Ejecutar(libro, usuario);
            _notificacion.Enviar($"{usuario.Nombre} realizó la operación sobre {libro.Titulo}");
        }

        public void MostrarLibros()
        {
            Console.WriteLine("\n Lista de libros en la biblioteca:");
            foreach (var libro in _libros)
            {
                Console.WriteLine($"- {libro.Titulo} | Autor: {libro.Autor} | Disponible: {libro.Disponible}");
            }
        }
    }
}
