using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Api.Models;

namespace PruebaTecnica.Api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Patient>  Patients  => Set<Patient>();
        public DbSet<Medico>   Medicos   => Set<Medico>();
        public DbSet<Consulta> Consultas => Set<Consulta>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Patient>(entity =>
            {
                entity.ToTable("Patients");
                entity.HasKey(p => p.PatientId);
                entity.Property(p => p.PatientId).UseIdentityColumn();
                entity.Property(p => p.DocumentType).HasMaxLength(10).IsRequired();
                entity.Property(p => p.DocumentNumber).HasMaxLength(20).IsRequired();
                entity.Property(p => p.FirstName).HasMaxLength(80).IsRequired();
                entity.Property(p => p.LastName).HasMaxLength(80).IsRequired();
                entity.Property(p => p.BirthDate).HasColumnType("date").IsRequired();
                entity.Property(p => p.PhoneNumber).HasMaxLength(20);
                entity.Property(p => p.Email).HasMaxLength(120);
                entity.Property(p => p.CreatedAt)
                    .HasColumnType("datetime2")
                    .HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(p => new { p.DocumentType, p.DocumentNumber })
                    .IsUnique()
                    .HasDatabaseName("UQ_Patients_DocumentType_DocumentNumber");
            });

            modelBuilder.Entity<Medico>(entity =>
            {
                entity.ToTable("Medicos");
                entity.HasKey(m => m.MedicoId);
                entity.Property(m => m.MedicoId).UseIdentityColumn();
                entity.Property(m => m.Nombre).HasMaxLength(100).IsRequired();
                entity.Property(m => m.Especialidad).HasMaxLength(100).IsRequired();
            });

            modelBuilder.Entity<Consulta>(entity =>
            {
                entity.ToTable("Consultas");
                entity.HasKey(c => c.ConsultaId);
                entity.Property(c => c.ConsultaId).UseIdentityColumn();
                entity.Property(c => c.FechaConsulta).HasColumnType("datetime").IsRequired();
                entity.Property(c => c.Diagnostico).HasMaxLength(200).IsRequired();
                entity.Property(c => c.ValorConsulta).HasColumnType("decimal(18,2)").IsRequired();

                // Cascade: borrar un paciente elimina sus consultas (sin paciente no tiene sentido el historial).
                entity.HasOne(c => c.Patient)
                    .WithMany(p => p.Consultas)
                    .HasForeignKey(c => c.PatientId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Restrict: no se puede borrar un médico con consultas registradas (protege el historial clínico).
                entity.HasOne(c => c.Medico)
                    .WithMany(m => m.Consultas)
                    .HasForeignKey(c => c.MedicoId)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
