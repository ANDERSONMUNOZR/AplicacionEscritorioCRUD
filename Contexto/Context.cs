using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AplicacionesEscritorioCRUD.Contexto
{
    public class Context : DbContext
    {
        public DbSet<Clases.Estudiante> Estudiantes { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Configura la cadena de conexión a tu base de datos proyecto hecho en SQL Server
            optionsBuilder.UseSqlServer("Server=PC6_LAB1\\MSSQLSERVER_2026;Database=MunozEstudiante072026;User Id=sa;Password=123456;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configura las propiedades de la entidad Estudiante
            modelBuilder.Entity<Clases.Estudiante>(entity =>
            {
                entity.HasKey(e => e.Cedula); // Clave primaria
                entity.Property(e => e.Nombres).HasMaxLength(100);
                entity.Property(e => e.Apellidos).HasMaxLength(100);
                entity.Property(e => e.FechaNacimiento);
                entity.Property(e => e.Sexo).HasMaxLength(50);
                entity.Property(e => e.Estado_civil).HasMaxLength(50);
                entity.Property(e => e.Es_becado);
                entity.Property(e => e.Direccion).HasMaxLength(200);
                entity.Property(e => e.Carrera).HasMaxLength(100);
                entity.Property(e => e.Costo_pension);
                entity.Property(e => e.Semestre);
            });
        }
    }
}