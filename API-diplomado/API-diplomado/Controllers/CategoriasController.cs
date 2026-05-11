using API_diplomado.Data;
using API_diplomado.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API_diplomado.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Obtiene la lista completa de categorías.
        /// </summary>
        /// <returns>Lista de CategoriaDto</returns>
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaDto>>> GetCategorias()
        {
            var categorias = await _context.Categorias
                .Select(c => new CategoriaDto
                {
                    Id = c.Id,
                    Nombre = c.Nombre,
                    Descripcion = c.Descripcion
                })
                .ToListAsync();

            return Ok(categorias);
        }

        /// <summary>
        /// Obtiene una categoría específica por su ID.
        /// </summary>
        /// <param name="id">ID de la categoría</param>
        /// <returns>CategoriaDto si existe, NotFound si no</returns>
        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaDto>> GetCategoria(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
            {
                return NotFound(new { mensaje = "Categoría no encontrada" });
            }

            var categoriaDto = new CategoriaDto
            {
                Id = categoria.Id,
                Nombre = categoria.Nombre,
                Descripcion = categoria.Descripcion
            };

            return Ok(categoriaDto);
        }

        /// <summary>
        /// Crea una nueva categoría.
        /// </summary>
        /// <param name="crearCategoriaDto">Datos de la categoría a crear</param>
        /// <returns>La categoría creada con su ID</returns>
        [HttpPost]
        public async Task<ActionResult> PostCategoria([FromBody] CrearCategoriaDto crearCategoriaDto)
        {
            try
            {
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(crearCategoriaDto.Nombre))
                {
                    return BadRequest(new { mensaje = "El nombre de la categoría es obligatorio" });
                }

                // Crear la nueva categoría
                var nuevaCategoria = new API_diplomado.Models.Categoria
                {
                    Nombre = crearCategoriaDto.Nombre.Trim(),
                    Descripcion = crearCategoriaDto.Descripcion?.Trim()
                };

                _context.Categorias.Add(nuevaCategoria);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetCategoria), new { id = nuevaCategoria.Id }, 
                    new { mensaje = "Categoría creada exitosamente", id = nuevaCategoria.Id, nombre = nuevaCategoria.Nombre });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error al guardar la categoría: {ex.Message}" });
            }
        }

        /// <summary>
        /// Actualiza una categoría existente.
        /// </summary>
        /// <param name="id">ID de la categoría a actualizar</param>
        /// <param name="crearCategoriaDto">Nuevos datos de la categoría</param>
        /// <returns>Mensaje de éxito o error</returns>
        [HttpPut("{id}")]
        public async Task<ActionResult> PutCategoria(int id, [FromBody] CrearCategoriaDto crearCategoriaDto)
        {
            try
            {
                // Validar que el nombre no esté vacío
                if (string.IsNullOrWhiteSpace(crearCategoriaDto.Nombre))
                {
                    return BadRequest(new { mensaje = "El nombre de la categoría es obligatorio" });
                }

                // Buscar la categoría
                var categoria = await _context.Categorias.FindAsync(id);

                if (categoria == null)
                {
                    return NotFound(new { mensaje = "Categoría no encontrada" });
                }

                // Actualizar los datos
                categoria.Nombre = crearCategoriaDto.Nombre.Trim();
                categoria.Descripcion = crearCategoriaDto.Descripcion?.Trim();

                _context.Categorias.Update(categoria);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Categoría actualizada exitosamente", id = categoria.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error al actualizar la categoría: {ex.Message}" });
            }
        }

        /// <summary>
        /// Elimina una categoría. No permite eliminar si tiene productos asignados.
        /// </summary>
        /// <param name="id">ID de la categoría a eliminar</param>
        /// <returns>Mensaje de éxito o error</returns>
        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCategoria(int id)
        {
            try
            {
                // Buscar la categoría
                var categoria = await _context.Categorias.FindAsync(id);

                if (categoria == null)
                {
                    return NotFound(new { mensaje = "Categoría no encontrada" });
                }

                // Verificar si la categoría tiene productos asignados
                var productosEnCategoria = await _context.Productos
                    .Where(p => p.CategoriaId == id)
                    .CountAsync();

                if (productosEnCategoria > 0)
                {
                    return BadRequest(new 
                    { 
                        mensaje = $"No se puede eliminar la categoría porque tiene {productosEnCategoria} producto(s) asignado(s). Debe reasignar o eliminar los productos primero." 
                    });
                }

                // Eliminar la categoría
                _context.Categorias.Remove(categoria);
                await _context.SaveChangesAsync();

                return Ok(new { mensaje = "Categoría eliminada exitosamente" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensaje = $"Error al eliminar la categoría: {ex.Message}" });
            }
        }
    }
}
