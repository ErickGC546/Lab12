using System;

namespace WebApplication1.Models
{
    public class Matricula
    {
        public int Id { get; set; }
        public int EstudianteId { get; set; }
        public int CursoId { get; set; }
        public DateTime FechaMatricula { get; set; } = DateTime.UtcNow;

        // Logical deletion flag
        public bool IsDeleted { get; set; } = false;

        // Navegación
        public Estudiante? Estudiante { get; set; }
        public Curso? Curso { get; set; }
    }
}