using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using webApi.Models;

namespace webApi.Data
{
    public class ProyectoContext : DbContext
    {
        public ProyectoContext(DbContextOptions<ProyectoContext> options)
            : base(options)
        {
        }

        public DbSet<webApi.Models.Estudiante> Estudiantes { get; set; }

        public DbSet<webApi.Models.Curso> Cursos { get; set; }

        public DbSet<webApi.Models.Matricula> Matriculas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            List<Estudiante> estudiantesIniciales = new List<Estudiante>();
            estudiantesIniciales.Add(new Estudiante { EstudianteId = 1, Nombre = "Juan Perez", Documento = "123456789", Edad = 20, Correo = "juanaguirre@juan.com" });
            modelBuilder.Entity<Estudiante>(estudiante =>
            {
                estudiante.ToTable("Estudiantes");
                estudiante.HasKey(e => e.EstudianteId);
                estudiante.Property(e => e.Nombre).IsRequired().HasMaxLength(100);
                estudiante.Property(e => e.Documento).IsRequired().HasMaxLength(20);
                estudiante.Property(e => e.Edad).IsRequired();
                estudiante.Property(e => e.Correo).IsRequired().HasMaxLength(100);
                estudiante.HasData(estudiantesIniciales);

            });
            List<Curso> cursosIniciales = new List<Curso>();
            cursosIniciales.Add(new Curso { CursoId = 1, Nombre = "Matematicas", Codigo = "MAT101", Creditos = 3 });
            modelBuilder.Entity<Curso>(curso =>
            {
                curso.ToTable("Cursos");
                curso.HasKey(c => c.CursoId);
                curso.Property(c => c.Nombre).IsRequired().HasMaxLength(100);
                curso.Property(c => c.Codigo).IsRequired().HasMaxLength(20);
                curso.Property(c => c.Creditos).IsRequired();
                curso.HasData(cursosIniciales);
            });
            List<Matricula> matriculasIniciales = new List<Matricula>();
            matriculasIniciales.Add(new Matricula { 
            MatriculaId = 1, 
            EstudianteId = 1, 
            CursoId = 1, 
            Fecha = new DateTime(2024, 01, 01) 
        });
            modelBuilder.Entity<Matricula>(matricula =>
            {
                matricula.ToTable("Matriculas");
                matricula.HasKey(m => m.MatriculaId);
                matricula.Property(m => m.Fecha).IsRequired();
                matricula.HasOne(m => m.Estudiante)
                         .WithMany(e => e.Matriculas)
                         .HasForeignKey(m => m.EstudianteId)
                         .OnDelete(DeleteBehavior.Cascade);
                matricula.HasOne(m => m.Curso)
                         .WithMany(c => c.Matriculas)
                         .HasForeignKey(m => m.CursoId)
                         .OnDelete(DeleteBehavior.Cascade);
                matricula.HasData(matriculasIniciales);
            });
            
        }

        
    }
}