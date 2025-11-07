using System.Collections.Generic;

namespace WebApplication1.Models
{
    public class Curso
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int Creditos { get; set; }

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navegación
        public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}