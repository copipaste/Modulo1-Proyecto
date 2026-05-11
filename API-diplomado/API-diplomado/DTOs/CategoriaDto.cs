namespace API_diplomado.DTOs
{
    /// <summary>
    /// DTO para la respuesta al listar/consultar categorías.
    /// </summary>
    public class CategoriaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }

    /// <summary>
    /// DTO para crear o actualizar una categoría.
    /// Los compañeros lo usarán al implementar el CRUD de categorías.
    /// </summary>
    public class CrearCategoriaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
    }
}
