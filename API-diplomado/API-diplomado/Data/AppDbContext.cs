using API_diplomado.Models;
using Microsoft.EntityFrameworkCore;

namespace API_diplomado.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar la relación 1:N entre Categoria y Producto
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.CategoriaId)
                .OnDelete(DeleteBehavior.Restrict); // Evitar eliminación en cascada

            // Configurar precisión del campo Precio
            modelBuilder.Entity<Producto>()
                .Property(p => p.Precio)
                .HasColumnType("decimal(18,2)");

            // ============================
            // SEED DATA (Datos Iniciales)
            // ============================

            // Categorías de ejemplo
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { Id = 1, Nombre = "Electrónica", Descripcion = "Dispositivos y gadgets electrónicos" },
                new Categoria { Id = 2, Nombre = "Ropa", Descripcion = "Prendas de vestir y accesorios" },
                new Categoria { Id = 3, Nombre = "Alimentos", Descripcion = "Productos alimenticios y bebidas" }
            );

            // Productos de ejemplo
            modelBuilder.Entity<Producto>().HasData(
                new Producto { Id = 1, Nombre = "Audífonos Bluetooth", Descripcion = "Audífonos inalámbricos con cancelación de ruido", Precio = 29.99m, Stock = 50, CategoriaId = 1 },
                new Producto { Id = 2, Nombre = "Cargador USB-C", Descripcion = "Cargador rápido de 65W", Precio = 12.50m, Stock = 100, CategoriaId = 1 },
                new Producto { Id = 3, Nombre = "Camiseta Algodón", Descripcion = "Camiseta 100% algodón talla M", Precio = 15.00m, Stock = 200, CategoriaId = 2 },
                new Producto { Id = 4, Nombre = "Café Molido 500g", Descripcion = "Café premium de origen colombiano", Precio = 8.75m, Stock = 80, CategoriaId = 3 }
            );
        }
    }
}
