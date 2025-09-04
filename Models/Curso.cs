using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace webApi.Models
{
    public class Curso
    {
        public int CursoId { get; set; }

        public string Nombre { get; set; } = "";
        public string Codigo { get; set; } = "";
        public int Creditos { get; set; }

        // Navegación: un curso puede tener muchas matrículas
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}