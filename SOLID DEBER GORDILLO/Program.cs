using System;
using SOLID_DEBER_GORDILLO.Interface;
using SOLID_DEBER_GORDILLO.Models;

class Program
{
    static void Main(string[] args)
    {
        // Elegir tipo de notificación
        INotificacion notificacion = new NotificacionEmail();
        Biblioteca biblioteca = new Biblioteca(notificacion);

        // Crear libros y usuarios
        Libro libro1 = new Libro { Id = 1, Titulo = "El Principito", Autor = "Antoine de Saint-Exupéry" };
        Libro libro2 = new Libro { Id = 2, Titulo = "1984", Autor = "George Orwell" };
        Usuario usuario1 = new Usuario { Id = 1, Nombre = "Luis" };
        Usuario usuario2 = new Usuario { Id = 2, Nombre = "Ana" };

        biblioteca.AgregarLibro(libro1);
        biblioteca.AgregarLibro(libro2);

        // Operaciones
        IOperacionBiblioteca prestamo = new Prestamo();
        IOperacionBiblioteca devolucion = new Devolucion();

        // Mostrar estado inicial
        biblioteca.MostrarLibros();

        Console.WriteLine("\n--- Operaciones ---\n");

        biblioteca.ProcesarOperacion(prestamo, libro1, usuario1);
        biblioteca.ProcesarOperacion(prestamo, libro2, usuario2);
        biblioteca.ProcesarOperacion(devolucion, libro1, usuario1);

        // Mostrar estado final
        biblioteca.MostrarLibros();

        Console.WriteLine("\nPresiona cualquier tecla para salir...");
        Console.ReadKey();
    }
}
