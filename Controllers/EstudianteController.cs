using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using webApi.Models;
using webApi.Services;
using Microsoft.Extensions.Logging;



namespace webApi.Controllers
{
    [Route("api/[controller]")]
    public class EstudianteController : ControllerBase
    {
        IEstudianteService _estudianteService;
        private readonly ILogger<EstudianteController> _logger;

        public EstudianteController(IEstudianteService estudianteService, ILogger<EstudianteController> logger)
        {
            _estudianteService = estudianteService;
            _logger = logger;

        }

        [HttpGet]
        public IActionResult GetAll()
        {
            
            var estudiantes = _estudianteService.GetAll();
            return Ok(estudiantes);
        }

        // ✅ GET: api/estudiante/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            
            var estudiante = await _estudianteService.GetByIdAsync(id);
            if (estudiante == null)
                return NotFound(new { mensaje = "Estudiante no encontrado" });

            return Ok(estudiante);
        }

        // ✅ POST: api/estudiante
        [HttpPost]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            var nuevoEstudiante = await _estudianteService.SaveAsync(estudiante);
            return CreatedAtAction(nameof(GetById), new { id = nuevoEstudiante.EstudianteId }, nuevoEstudiante);
        }

        // ✅ PUT: api/estudiante/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Estudiante estudiante)
        {
            var actualizado = await _estudianteService.UpdateAsync(id, estudiante);
            if (!actualizado)
                return NotFound(new { mensaje = "No se pudo actualizar, estudiante no encontrado" });

            return Ok(new { mensaje = "Estudiante actualizado correctamente" });
        }

        // ✅ DELETE: api/estudiante/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _estudianteService.DeleteAsync(id);
            if (!eliminado)
                return NotFound(new { mensaje = "No se pudo eliminar, estudiante no encontrado" });

            return Ok(new { mensaje = "Estudiante eliminado correctamente" });
        }
    }
}