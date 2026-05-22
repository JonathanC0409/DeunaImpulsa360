using DeunaImpulsa360.Models;
using Microsoft.EntityFrameworkCore;

namespace DeunaImpulsa360.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Usuario> Usuarios => Set<Usuario>();
        public DbSet<CategoriaNegocio> CategoriasNegocio => Set<CategoriaNegocio>();
        public DbSet<Negocio> Negocios => Set<Negocio>();
        public DbSet<ItemNegocio> ItemsNegocio => Set<ItemNegocio>();
        public DbSet<Venta> Ventas => Set<Venta>();
        public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();
        public DbSet<Promocion> Promociones => Set<Promocion>();
        public DbSet<GiroRuleta> GirosRuleta => Set<GiroRuleta>();
        public DbSet<Recompensa> Recompensas => Set<Recompensa>();
        public DbSet<AlertaNegocio> AlertasNegocio => Set<AlertaNegocio>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Venta 1:1 GiroRuleta (dependiente: GiroRuleta)
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.GiroRuleta)
                .WithOne(g => g.Venta)
                .HasForeignKey<GiroRuleta>(g => g.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            // GiroRuleta 1:1 Recompensa (dependiente: Recompensa)
            modelBuilder.Entity<GiroRuleta>()
                .HasOne(g => g.Recompensa)
                .WithOne(r => r.GiroRuleta)
                .HasForeignKey<Recompensa>(r => r.IdGiroRuleta)
                .OnDelete(DeleteBehavior.Restrict);

            // Evitar múltiples cascadas hacia Usuario
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(u => u.Ventas)
                .HasForeignKey(v => v.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiroRuleta>()
                .HasOne(g => g.Cliente)
                .WithMany(u => u.GirosRuleta)
                .HasForeignKey(g => g.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Recompensa>()
                .HasOne(r => r.Cliente)
                .WithMany(u => u.Recompensas)
                .HasForeignKey(r => r.IdCliente)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Negocio>()
                .HasOne(n => n.UsuarioPropietario)
                .WithMany()
                .HasForeignKey(n => n.IdUsuarioPropietario)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Negocio>()
                .HasOne(n => n.CategoriaNegocio)
                .WithMany(c => c.Negocios)
                .HasForeignKey(n => n.IdCategoriaNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ItemNegocio>()
                .HasOne(i => i.Negocio)
                .WithMany(n => n.ItemsNegocio)
                .HasForeignKey(i => i.IdNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Negocio)
                .WithMany(n => n.Ventas)
                .HasForeignKey(v => v.IdNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Venta)
                .WithMany(v => v.DetallesVenta)
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.ItemNegocio)
                .WithMany(i => i.DetallesVenta)
                .HasForeignKey(d => d.IdItemNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Promocion>()
                .HasOne(p => p.Negocio)
                .WithMany(n => n.Promociones)
                .HasForeignKey(p => p.IdNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Promocion>()
                .HasOne(p => p.ItemNegocio)
                .WithMany(i => i.Promociones)
                .HasForeignKey(p => p.IdItemNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<GiroRuleta>()
                .HasOne(g => g.Promocion)
                .WithMany(p => p.GirosRuleta)
                .HasForeignKey(g => g.IdPromocion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Recompensa>()
                .HasOne(r => r.Promocion)
                .WithMany(p => p.Recompensas)
                .HasForeignKey(r => r.IdPromocion)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AlertaNegocio>()
                .HasOne(a => a.Negocio)
                .WithMany(n => n.AlertasNegocio)
                .HasForeignKey(a => a.IdNegocio)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<AlertaNegocio>()
                .HasOne(a => a.ItemNegocio)
                .WithMany(i => i.AlertasNegocio)
                .HasForeignKey(a => a.IdItemNegocio)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
