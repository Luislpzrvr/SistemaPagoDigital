using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using SistemaPagoDigital.Models;

namespace SistemaPagoDigital.Data
{
    public class AppDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(
            DbContextOptions<AppDbContext> options
        ) : base(options)
        {
        }

        public DbSet<Cuenta> Cuentas
        {
            get;
            set;
        }

        public DbSet<Recarga> Recargas
        {
            get;
            set;
        }

        public DbSet<Cobro> Cobros
        {
            get;
            set;
        }

        public DbSet<Pago> Pagos
        {
            get;
            set;
        }

        public DbSet<Movimiento> Movimientos
        {
            get;
            set;
        }

        protected override void OnModelCreating(
            ModelBuilder builder
        )
        {
            base.OnModelCreating(builder);

            // =====================================
            // CUENTA
            // =====================================

            builder.Entity<Cuenta>()
                .HasOne(c => c.Usuario)
                .WithOne(u => u.Cuenta)
                .HasForeignKey<Cuenta>(c => c.UsuarioId);

            builder.Entity<Cuenta>()
                .Property(c => c.Saldo)
                .HasPrecision(18, 2);

            // =====================================
            // RECARGA
            // =====================================

            builder.Entity<Recarga>()
                .HasOne(r => r.Cuenta)
                .WithMany()
                .HasForeignKey(r => r.CuentaId);

            builder.Entity<Recarga>()
                .Property(r => r.Monto)
                .HasPrecision(18, 2);

            // =====================================
            // COBRO
            // =====================================

            builder.Entity<Cobro>()
                .HasOne(c => c.Conductor)
                .WithMany()
                .HasForeignKey(c => c.ConductorId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Cobro>()
                .Property(c => c.Monto)
                .HasPrecision(18, 2);

            // Un código puede volver a usarse cuando el cobro anterior deja de estar pendiente.
            builder.Entity<Cobro>()
                .HasIndex(c => c.CodigoVerificacion)
                .HasDatabaseName("UX_Cobros_CodigoPendiente")
                .IsUnique()
                .HasFilter("[Estado] = 'Pendiente'");

            // =====================================
            // PAGO
            // =====================================

            builder.Entity<Pago>()
                .HasOne(p => p.Cobro)
                .WithMany()
                .HasForeignKey(p => p.CobroId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Pago>()
                .HasOne(p => p.Cliente)
                .WithMany()
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Pago>()
                .Property(p => p.Monto)
                .HasPrecision(18, 2);

            // =====================================
            // MOVIMIENTO
            // =====================================

            builder.Entity<Movimiento>()
                .HasOne(m => m.Cuenta)
                .WithMany(c => c.Movimientos)
                .HasForeignKey(m => m.CuentaId);

            builder.Entity<Movimiento>()
                .Property(m => m.Monto)
                .HasPrecision(18, 2);

            builder.Entity<Movimiento>()
                .Property(m => m.SaldoResultante)
                .HasPrecision(18, 2);
        }
    }
}
