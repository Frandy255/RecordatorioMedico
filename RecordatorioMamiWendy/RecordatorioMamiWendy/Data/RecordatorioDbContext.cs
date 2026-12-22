using Microsoft.EntityFrameworkCore;
using RecordatorioMamiWendy.Models;
using RecordatorioMamiWendy.Data;

namespace RecordatorioMamiWendy.Data
{
    public class RecordatorioDbContext : DbContext
    {
        public RecordatorioDbContext(DbContextOptions<RecordatorioDbContext> options)
            : base(options)
        {
        }

        internal DbSet<Compuesto> Compuestos { get; set; }
        internal DbSet<Horario> Horarios { get; set; }
        internal DbSet<Medicamento> Medicamentos { get; set; }
        internal DbSet<MediComp> mediComps { get; set; }
        internal DbSet<Toma> tomas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //RELACIONES
            modelBuilder.Entity<MediComp>()
                .HasOne<Medicamento>()
                .WithMany()
                .HasForeignKey(m => m.MedicamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<MediComp>()
                .HasOne<Compuesto>()
                .WithMany()
                .HasForeignKey(c => c.CompuestoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Horario>()
                .HasOne<Medicamento>()
                .WithMany()
                .HasForeignKey(h => h.MedicamentoId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Toma>()
                .HasOne<Horario>()
                .WithMany()
                .HasForeignKey(t => t.HorarioId)
                .OnDelete(DeleteBehavior.Restrict);


            //RESTRICCIONES
            modelBuilder.Entity<Horario>()
                .Property(x => x.MedicamentoId)
                .IsRequired();

            modelBuilder.Entity<Toma>()
                .Property(x => x.HorarioId)
                .IsRequired();

            modelBuilder.Entity<MediComp>()
                .Property(x => x.MedicamentoId)
                .IsRequired();

            modelBuilder.Entity<MediComp>()
                .Property(x => x.CompuestoId)
                .IsRequired();


            //LIMITES DE CARACTERES
            modelBuilder.Entity<Medicamento>()
                .Property(x => x.NombreMedicamento)
                .HasMaxLength(50);

            modelBuilder.Entity<Medicamento>()
                .Property(x => x.UsoMedicamento)
                .HasMaxLength(150);

            modelBuilder.Entity<Compuesto>()
                .Property(x => x.NombreCompuesto)
                .HasMaxLength(50);

            modelBuilder.Entity<Toma>()
                .Property(x => x.Estado)
                .HasMaxLength(25);

            modelBuilder.Entity<Toma>()
                .Property(x => x.Comentario)
                .HasMaxLength(150);


            //VALORES POR DEFECTO
            modelBuilder.Entity<Toma>()
                .Property(x => x.Comentario)
                .HasDefaultValue("Comentario omitido");

            modelBuilder.Entity<Medicamento>()
                .Property(x => x.EstadoMedicamento)
                .HasDefaultValue(1);

        }


        
    }


}
