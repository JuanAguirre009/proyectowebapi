using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace webApi.Models
{
    public class Matricula
    {
        public int MatriculaId { get; set; }

        public DateTime Fecha { get; set; } = DateTime.UtcNow;

        // FK hacia Estudiante (por convención EF mapeará esto como FK)
        public int EstudianteId { get; set; }
       
        public virtual Estudiante Estudiante { get; set; } 

      
        public int CursoId { get; set; }
        // Propiedad de navegación al curso
        public virtual Curso Curso { get; set; }
    }
}