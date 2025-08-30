using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SOLID_DEBER_GORDILLO.Models
{
    // S=Single Responsibility Principle
    // Cada clase tiene UNA sola responsabilidad
    public class Libro
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Autor { get; set; }
        public bool Disponible { get; set; } = true;
    }
}
