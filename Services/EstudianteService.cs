using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using webApi.Data;
using webApi.Models;

namespace webApi.Services
{
    public class EstudianteService : IEstudianteService
    {
        ProyectoContext _context;
        public EstudianteService(ProyectoContext context)
        {
            _context = context;
        }
        public  IEnumerable<Estudiante> GetAll()
        {
            return _context.Estudiantes
                           .Include(e => e.Matriculas) 
                           .ToList();
        }

        // ✅ Obtener un estudiante por Id
        public async Task<Estudiante?> GetByIdAsync(int id)
        {
            return await _context.Estudiantes
                                 .Include(e => e.Matriculas) 
                                 .FirstOrDefaultAsync(e => e.EstudianteId == id);
        }

        // ✅ Crear un estudiante
        public async Task<Estudiante> SaveAsync(Estudiante estudiante)
        {
            _context.Estudiantes.Add(estudiante);
            await _context.SaveChangesAsync();
            return estudiante;
        }

        // ✅ Actualizar un estudiante
        public async Task<bool> UpdateAsync(int id, Estudiante estudiante)
        {
            var estudianteActual = await _context.Estudiantes.FindAsync(id);
            if (estudianteActual == null)
            {
                return false;
            }
            estudianteActual.Nombre = estudiante.Nombre;
            estudianteActual.Documento = estudiante.Documento;
            estudianteActual.Edad = estudiante.Edad;
            estudianteActual.Correo = estudiante.Correo;

            await _context.SaveChangesAsync();
             return true;
    }
        // ✅ Eliminar un estudiante
        public async Task<bool> DeleteAsync(int id)
        {
            var estudiante = await _context.Estudiantes.FindAsync(id);
            if (estudiante == null) return false;

            _context.Estudiantes.Remove(estudiante);
            await _context.SaveChangesAsync();
            return true;
        }



    }
    public interface IEstudianteService
    {
        IEnumerable<Estudiante> GetAll();
        Task<Estudiante?> GetByIdAsync(int id);
        Task<Estudiante> SaveAsync(Estudiante estudiante);
        Task<bool> UpdateAsync(int id, Estudiante estudiante);
        Task<bool> DeleteAsync(int id);
      
    }
}