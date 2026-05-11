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

        // ================================================
        // TODO: Los compañeros implementarán los siguientes
        // endpoints usando los DTOs ya definidos:
        //
        // GET    api/productos/{id}  → Obtener por ID
        // POST   api/productos       → Crear producto
        // PUT    api/productos/{id}  → Actualizar producto
        // DELETE api/productos/{id}  → Eliminar producto
        // ================================================
    }
}
