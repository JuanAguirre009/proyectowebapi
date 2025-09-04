using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace webApi.Models
{
    public class Estudiante
    {
        // PK (por convención EF Core detecta EstudianteId como clave primaria)
        public int EstudianteId { get; set; }

        // Propiedades del modelo
        public string Nombre { get; set; } = "";
        public string Documento { get; set; } = "";
        public int Edad { get; set; }
        public string Correo { get; set; } = "";

        // Navegación: un estudiante puede tener muchas matrículas
        // Inicializamos la colección para evitar null reference
        public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    }
}