namespace API_diplomado.DTOs
{
    /// <summary>
    /// DTO para la respuesta al listar/consultar productos.
    /// Incluye el nombre de la categoría para evitar consultas adicionales en el frontend.
    /// </summary>
    public class ProductoDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
        public string CategoriaNombre { get; set; } = string.Empty;
    }

    /// <summary>
    /// DTO para crear o actualizar un producto.
    /// Los compañeros lo usarán al implementar POST y PUT.
    /// </summary>
    public class CrearProductoDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public int CategoriaId { get; set; }
    }
}
