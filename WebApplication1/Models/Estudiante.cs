using System;
using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Estudiante
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public DateTime FechaNacimiento { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navegación
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}