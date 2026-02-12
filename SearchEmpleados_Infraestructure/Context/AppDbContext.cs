using Microsoft.EntityFrameworkCore;
using SearchEmpleados_Domain.Entidades;

namespace SearchEmpleados_Infraestructure.Context
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Empleado> Empleado { get; set; }
        public DbSet<Empresa> Empresa { get; set; }
        public DbSet<Movimiento> Movimiento { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            #region Empleado
            modelBuilder.Entity<Empleado>(empleado =>
            {
                empleado.HasKey(e => e.EmpleadoId);
                empleado.Property(e => e.EmpleadoId).ValueGeneratedOnAdd();
                empleado.Property(e => e.Nombre).HasMaxLength(100).IsRequired();
                empleado.Property(e => e.Email).IsRequired();
                empleado.Property(e => e.Activo).IsRequired();
                empleado.Property(e => e.EmpresaId).IsRequired();

                // Relacion 1 empleado / muchas empresas
                empleado.HasOne(e => e.Empresa)
                        .WithMany(em => em.Empleados)
                        .HasForeignKey(e => e.EmpresaId);

            });
            #endregion

            #region Movimiento
            modelBuilder.Entity<Movimiento>(movimiento =>
            {
                movimiento.HasKey(m => m.MovimientoId);
                movimiento.Property(m => m.MovimientoId).ValueGeneratedOnAdd();
                movimiento.Property(m => m.EmpleadoId).IsRequired();
                movimiento.Property(m => m.Fecha).IsRequired();
                movimiento.Property(m => m.Tipo).IsRequired();


                movimiento.HasOne(m => m.Empleado)
                            .WithMany(e => e.Movimientos)
                            .HasForeignKey(m => m.EmpleadoId);
            });
            #endregion

            #region Empresa
            modelBuilder.Entity<Empresa>(empresa =>
            {
                empresa.HasKey(e => e.EmpresaId);
                empresa.Property(e => e.EmpresaId).ValueGeneratedOnAdd();
                empresa.Property(e => e.NombreEmpresa).HasMaxLength(100).IsRequired();
            });
            #endregion
        }
    }
}
