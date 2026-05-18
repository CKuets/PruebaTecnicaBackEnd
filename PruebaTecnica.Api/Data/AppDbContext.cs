// =====================================================================
// AppDbContext.cs — Contexto de base de datos de Entity Framework Core.
// Es el puente entre los modelos C# y las tablas SQL Server.
// Aquí se configura el esquema mediante Fluent API (más explícito y
// completo que las Data Annotations en los modelos).
// =====================================================================

using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Data
{
    // DbContext es la clase base de EF Core que gestiona la conexión,
    // el seguimiento de cambios y las operaciones CRUD contra la BD.
    public class AppDbContext : DbContext
    {
        // El constructor recibe las opciones desde Program.cs (cadena de conexión, proveedor).
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        // DbSet<T> representa una tabla en la BD y expone métodos LINQ para consultarla.
        // Se usan en los repositorios: _context.Patients.Where(...).ToListAsync()
        public DbSet<Patient> Patients => Set<Patient>();
        public DbSet<Medico> Medicos => Set<Medico>();
        public DbSet<Consulta> Consultas => Set<Consulta>();

        // OnModelCreating se ejecuta una sola vez al arrancar la app.
        // Aquí se aplica la configuración Fluent API que complementa o reemplaza
        // a las Data Annotations de los modelos.
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Llama a la implementación base para que EF Core configure sus convenciones.
            base.OnModelCreating(modelBuilder);

            // ── Configuración de Patients ─────────────────────────────────────
            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");                          // Nombre exacto de tabla en BD.
                entity.HasKey(p => p.PatientId);                    // Clave primaria.
                entity.Property(p => p.PatientId).UseIdentityColumn(); // Autoincremental en SQL Server.
                entity.Property(p => p.DocumentType).HasMaxLength(10).IsRequired();
                entity.Property(p => p.DocumentNumber).HasMaxLength(20).IsRequired();
                entity.Property(p => p.FirstName).HasMaxLength(80).IsRequired();
                entity.Property(p => p.LastName).HasMaxLength(80).IsRequired();
                entity.Property(p => p.BirthDate).HasColumnType("date").IsRequired(); // Solo fecha, sin hora.
                entity.Property(p => p.PhoneNumber).HasMaxLength(20);   // Opcional (nullable).
                entity.Property(p => p.Email).HasMaxLength(120);        // Opcional (nullable).
                entity.Property(p => p.CreatedAt)
                    .HasColumnType("datetime2")
                    // El valor default lo pone SQL Server automáticamente al insertar.
                    .HasDefaultValueSql("GETUTCDATE()");

                // Índice único compuesto: no pueden existir dos pacientes con el mismo
                // tipo Y número de documento al mismo tiempo.
                entity.HasIndex(p => new { p.DocumentType, p.DocumentNumber })
                    .IsUnique()
                    .HasDatabaseName("UQ_Patients_DocumentType_DocumentNumber");
            });

            // ── Configuración de Medicos ──────────────────────────────────────
            modelBuilder.Entity<Medico>(entity =>
            {
                entity.ToTable("Medicos");
                entity.HasKey(m => m.MedicoId);
                entity.Property(m => m.MedicoId).UseIdentityColumn();
                entity.Property(m => m.Nombre).HasMaxLength(100).IsRequired();
                entity.Property(m => m.Especialidad).HasMaxLength(100).IsRequired();
            });

            // ── Configuración de Consultas y sus relaciones ───────────────────
            modelBuilder.Entity<Consulta>(entity =>
            {
                entity.ToTable("Consultas");
                entity.HasKey(c => c.ConsultaId);
                entity.Property(c => c.ConsultaId).UseIdentityColumn();
                entity.Property(c => c.FechaConsulta).HasColumnType("datetime").IsRequired();
                entity.Property(c => c.Diagnostico).HasMaxLength(200).IsRequired();
                entity.Property(c => c.ValorConsulta).HasColumnType("decimal(18,2)").IsRequired();

                // Relación Consulta → Patient (muchos a uno).
                // DeleteBehavior.Cascade: si se elimina el paciente, se eliminan
                // todas sus consultas automáticamente (regla de negocio: sin paciente
                // no tiene sentido guardar el historial de esa persona).
                entity.HasOne(c => c.Patient)
                    .WithMany(p => p.Consultas)
                    .HasForeignKey(c => c.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Relación Consulta → Medico (muchos a uno).
                // DeleteBehavior.Restrict: no se puede eliminar un médico que tenga
                // consultas registradas. Protege la integridad del historial clínico.
                entity.HasOne(c => c.Medico)
                    .WithMany(m => m.Consultas)
                    .HasForeignKey(c => c.MedicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
