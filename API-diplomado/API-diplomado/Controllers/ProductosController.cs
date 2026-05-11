using API_diplomado.Data;
using API_diplomado.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_diplomado.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene la lista completa de productos con el nombre de su categoría.
        /// </summary>
        /// <returns>Lista de ProductoDto</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoDto>>> GetProductos()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .Select(p => new ProductoDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descripcion = p.Descripcion,
                    Precio = p.Precio,
                    Stock = p.Stock,
                    CategoriaId = p.CategoriaId,
                    CategoriaNombre = p.Categoria.Nombre
                })
                .ToListAsync();

            return Ok(productos);
        }

        /// <summary>
        /// Crea un nuevo producto en la base de datos (Tu Historia de Usuario).
        /// </summary>
        [HttpPost]
        public async Task<ActionResult> PostProducto([FromBody] ProductoDto nuevoProductoDto)
        {
            try
            {
                // Mapear los datos que llegan desde la web hacia nuestra entidad de Base de Datos
                var nuevoProducto = new API_diplomado.Models.Producto
                {
                    Nombre = nuevoProductoDto.Nombre,
                    Descripcion = nuevoProductoDto.Descripcion,
                    Precio = nuevoProductoDto.Precio,
                    Stock = nuevoProductoDto.Stock,
                    CategoriaId = nuevoProductoDto.CategoriaId
                };

                // Agregar el producto al "contexto" de Entity Framework
                _context.Productos.Add(nuevoProducto);

                // Guardar los cambios permanentemente en la base de datos
                await _context.SaveChangesAsync();

                // Retornar un mensaje de éxito 
                return Ok(new { mensaje = "Producto registrado con éxito", id = nuevoProducto.Id });
            }
            catch (Exception ex)
            {
                // Si algo sale mal, devolvemos un error de servidor
                return StatusCode(500, $"Error al guardar el producto: {ex.Message}");
            }
        }

        // ================================================
        // TODO: Los compañeros implementarán los siguientes
        // endpoints usando los DTOs ya definidos:
        //
        // GET    api/productos/{id}  → Obtener por ID
        // PUT    api/productos/{id}  → Actualizar producto
        // DELETE api/productos/{id}  → Eliminar producto
        // ================================================

        /// <summary>
        /// Actualiza un producto existente
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult> PutProducto(int id, [FromBody] CrearProductoDto productoDto)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            // Actualizar los campos
            producto.Nombre = productoDto.Nombre;
            producto.Descripcion = productoDto.Descripcion;
            producto.Precio = productoDto.Precio;
            producto.Stock = productoDto.Stock;
            producto.CategoriaId = productoDto.CategoriaId;

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Producto actualizado correctamente" });
        }

        /// <summary>
        /// Elimina un producto
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
            {
                return NotFound(new { mensaje = "Producto no encontrado" });
            }

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Producto eliminado correctamente" });
        }
    }
}