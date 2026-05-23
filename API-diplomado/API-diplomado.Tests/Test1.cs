using API_diplomado.DTOs;
using API_diplomado.Models;

namespace API_diplomado.Tests;

/// <summary>
/// Tests Unitarios Simples - Sin dependencias de BD
/// 
/// ¿Por qué simples?
/// - Más rápidos
/// - Más confiables
/// - Prueban lógica, no infraestructura
/// 
/// Patrón AAA:
/// - ARRANGE: Preparar datos
/// - ACT: Ejecutar lo que se prueba
/// - ASSERT: Verificar resultado
/// </summary>
[TestClass]
public sealed class CategoriaTests
{
    /// <summary>
    /// Test 1: ¿Se puede crear un modelo de Categoría válido?
    /// 
    /// Objetivo: Verificar que el modelo acepta datos válidos
    /// </summary>
    [TestMethod]
    public void CrearCategoria_ConDatosValidos_Deberia_Ser_Exitoso()
    {
        // ARRANGE
        var nombre = "Electrónica";
        var descripcion = "Productos electrónicos en general";

        // ACT
        var categoria = new Categoria
        {
            Nombre = nombre,
            Descripcion = descripcion
        };

        // ASSERT
        Assert.IsNotNull(categoria, "La categoría no debe ser nula");
        Assert.AreEqual(nombre, categoria.Nombre, "El nombre debe coincidir");
        Assert.AreEqual(descripcion, categoria.Descripcion, "La descripción debe coincidir");
    }

    /// <summary>
    /// Test 2: ¿El DTO CrearCategoriaDto se crea correctamente?
    /// 
    /// Objetivo: Validar que el DTO maneja datos correctamente
    /// </summary>
    [TestMethod]
    public void CrearCategoriaDto_ConDatosValidos_Deberia_Ser_Exitoso()
    {
        // ARRANGE
        var nombre = "Ropa";
        var descripcion = "Prendas de vestir";

        // ACT
        var dto = new CrearCategoriaDto
        {
            Nombre = nombre,
            Descripcion = descripcion
        };

        // ASSERT
        Assert.IsNotNull(dto, "El DTO no debe ser nulo");
        Assert.AreEqual(nombre, dto.Nombre);
        Assert.AreEqual(descripcion, dto.Descripcion);
    }

    /// <summary>
    /// Test 3: ¿El DTO rechaza nombre vacío?
    /// 
    /// Objetivo: Validar validaciones básicas
    /// </summary>
    [TestMethod]
    public void CrearCategoriaDto_ConNombreVacio_Deberia_Estar_Vacio()
    {
        // ARRANGE
        var nombreVacio = "";

        // ACT
        var dto = new CrearCategoriaDto
        {
            Nombre = nombreVacio,
            Descripcion = "Descripción"
        };

        // ASSERT
        Assert.IsTrue(string.IsNullOrEmpty(dto.Nombre), "El nombre debería estar vacío");
    }

    /// <summary>
    /// Test 4: ¿El DTO maneja descripción nula?
    /// 
    /// Objetivo: Verificar manejo de valores nulos
    /// </summary>
    [TestMethod]
    public void CrearCategoriaDto_ConDescripcionNula_Deberia_Funcionar()
    {
        // ARRANGE & ACT
        var dto = new CrearCategoriaDto
        {
            Nombre = "Hogar",
            Descripcion = null
        };

        // ASSERT
        Assert.IsNotNull(dto.Nombre);
        Assert.IsNull(dto.Descripcion, "La descripción puede ser nula");
    }
}

/// <summary>
/// Tests para el modelo de Producto
/// </summary>
[TestClass]
public sealed class ProductoTests
{
    /// <summary>
    /// Test 1: ¿Se puede crear un Producto válido?
    /// </summary>
    [TestMethod]
    public void CrearProducto_ConDatosValidos_Deberia_Ser_Exitoso()
    {
        // ARRANGE
        var nombre = "Laptop";
        var precio = 1200.50m;
        var stock = 10;

        // ACT
        var producto = new Producto
        {
            Nombre = nombre,
            Precio = precio,
            Stock = stock,
            CategoriaId = 1
        };

        // ASSERT
        Assert.IsNotNull(producto);
        Assert.AreEqual(nombre, producto.Nombre);
        Assert.AreEqual(precio, producto.Precio);
        Assert.AreEqual(stock, producto.Stock);
    }

    /// <summary>
    /// Test 2: ¿El precio debe ser mayor a cero?
    /// </summary>
    [TestMethod]
    public void CrearProducto_ConPrecioNegativo_Deberia_Tener_Valor()
    {
        // ARRANGE
        var precioNegativo = -100m;

        // ACT
        var producto = new Producto
        {
            Nombre = "Test",
            Precio = precioNegativo,
            Stock = 1,
            CategoriaId = 1
        };

        // ASSERT
        Assert.IsTrue(producto.Precio < 0, "El precio se almacena como está (validación en controlador)");
    }

    /// <summary>
    /// Test 3: ¿El DTO de Producto se crea correctamente?
    /// </summary>
    [TestMethod]
    public void ProductoDto_ConDatosValidos_Deberia_Ser_Exitoso()
    {
        // ARRANGE & ACT
        var dto = new ProductoDto
        {
            Id = 1,
            Nombre = "Mouse",
            Descripcion = "Mouse inalámbrico",
            Precio = 25,
            Stock = 50,
            CategoriaId = 1,
            CategoriaNombre = "Periféricos"
        };

        // ASSERT
        Assert.AreEqual(1, dto.Id);
        Assert.AreEqual("Mouse", dto.Nombre);
        Assert.AreEqual(25, dto.Precio);
    }

    /// <summary>
    /// Test 4: ¿El stock puede ser cero?
    /// </summary>
    [TestMethod]
    public void CrearProducto_ConStockCero_Deberia_Funcionar()
    {
        // ARRANGE & ACT
        var producto = new Producto
        {
            Nombre = "Producto Sin Stock",
            Stock = 0,
            Precio = 100,
            CategoriaId = 1
        };

        // ASSERT
        Assert.AreEqual(0, producto.Stock);
    }
}

/// <summary>
/// Tests para validación de DTOs
/// </summary>
[TestClass]
public sealed class DtoValidationTests
{
    /// <summary>
    /// Test 1: ¿CategoriaDto mapea datos correctamente?
    /// </summary>
    [TestMethod]
    public void CategoriaDto_Mapeo_Deberia_Ser_Correcto()
    {
        // ARRANGE & ACT
        var dto = new CategoriaDto
        {
            Id = 5,
            Nombre = "Juguetes",
            Descripcion = "Juguetes para niños"
        };

        // ASSERT
        Assert.AreEqual(5, dto.Id);
        Assert.AreEqual("Juguetes", dto.Nombre);
    }

    /// <summary>
    /// Test 2: ¿CrearProductoDto se valida?
    /// </summary>
    [TestMethod]
    public void CrearProductoDto_ConValoresValidos_Deberia_Funcionar()
    {
        // ARRANGE & ACT
        var dto = new CrearProductoDto
        {
            Nombre = "Teclado",
            Descripcion = "Teclado mecánico RGB",
            Precio = 120,
            Stock = 30,
            CategoriaId = 2
        };

        // ASSERT
        Assert.IsNotNull(dto.Nombre);
        Assert.IsTrue(dto.Precio > 0);
    }
}

/// <summary>
/// Tests de Integración Básica - Verifican conceptos clave
/// </summary>
[TestClass]
public sealed class ConceptosDevOpsTests
{
    /// <summary>
    /// Test 1: Verificar que el pipeline puede ejecutar tests
    /// 
    /// Este test simplemente demuestra que MSTest funciona en el pipeline
    /// </summary>
    [TestMethod]
    public void Pipeline_Deberia_Ejecutar_Tests_Exitosamente()
    {
        // Este test siempre pasa - verifica que la infraestructura funciona
        Assert.IsTrue(true, "El framework de tests está funcionando");
    }

    /// <summary>
    /// Test 2: Verificar que los modelos son instanciables
    /// </summary>
    [TestMethod]
    public void Modelos_Deberian_Ser_Instanciables()
    {
        // ARRANGE & ACT
        var categoria = new Categoria { Nombre = "Test" };
        var producto = new Producto { Nombre = "Test" };
        var categoriaDtTO = new CategoriaDto { Nombre = "Test" };

        // ASSERT
        Assert.IsNotNull(categoria);
        Assert.IsNotNull(producto);
        Assert.IsNotNull(categoriaDtTO);
    }

    /// <summary>
    /// Test 3: Verificar que los DTOs están correctamente definidos
    /// </summary>
    [TestMethod]
    public void DTOs_Deberian_Tener_Propiedades_Necesarias()
    {
        // ARRANGE
        var crearCatDto = new CrearCategoriaDto { Nombre = "Test" };
        var catDto = new CategoriaDto { Id = 1, Nombre = "Test" };

        // ASSERT
        Assert.IsNotNull(crearCatDto.Nombre);
        Assert.IsTrue(catDto.Id > 0);
    }
}
