
///Estudiantes: Nathaly Bejarano Rodriguez / Jorsua Redondo Jimenez
///Profesor: Luis Felipe Mora
///Proyecto 2 Tecnicas de programacion - GYM PLAN v2
///Universidad Politecnica Internacional

using Microsoft.EntityFrameworkCore;
using ProyectoGymPlan.Models;
using ProyectoGymPlanCore.Models;

namespace ProyectoGymPlan.Data
{
    public class GymPlanDbContext : DbContext
    {
        public GymPlanDbContext(DbContextOptions<GymPlanDbContext> options)
            : base(options)
        {
        }

        // Tablas del sistema
        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<UsuarioBasico> UsuariosBasicos => Set<UsuarioBasico>();
        public DbSet<Entrenador> Entrenadores => Set<Entrenador>();
        public DbSet<Administrador> Administradores => Set<Administrador>();
        public DbSet<Rutina> Rutinas => Set<Rutina>();
        public DbSet<Ejercicio> Ejercicios => Set<Ejercicio>();
        public DbSet<Medicion> Mediciones => Set<Medicion>();
        public DbSet<Insignias> Insignias => Set<Insignias>();
        public DbSet<ClaseVisitaGimnasio> Visitas => Set<ClaseVisitaGimnasio>();
        public DbSet<PagoMensualidad> Pagos => Set<PagoMensualidad>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de herencia de usuarios
            modelBuilder.Entity<Usuario>()
                .HasDiscriminator<string>("TipoUsuario")
                .HasValue<UsuarioBasico>("Basico")
                .HasValue<Entrenador>("Entrenador")
                .HasValue<Administrador>("Administrador");

            // Evita nombres de usuario duplicados
            modelBuilder.Entity<Usuario>()
                .HasIndex(u => u.NombreUsuario)
                .IsUnique();

            // Evita números de factura duplicados
            modelBuilder.Entity<PagoMensualidad>()
                .HasIndex(p => p.NumeroFactura)
                .IsUnique();

            // Relación entre clientes y sus facturas
            modelBuilder.Entity<UsuarioBasico>()
                .HasMany(u => u.Pagos)
                .WithOne()
                .HasForeignKey(p => p.UsuarioBasicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Precisión de los montos de dinero
            modelBuilder.Entity<UsuarioBasico>()
                .Property(u => u.MontoMensualidad)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PagoMensualidad>()
                .Property(p => p.Subtotal)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PagoMensualidad>()
                .Property(p => p.ImpuestoIva)
                .HasColumnType("decimal(18,2)");

            modelBuilder.Entity<PagoMensualidad>()
                .Property(p => p.MontoTotal)
                .HasColumnType("decimal(18,2)");
        }
    }
}
