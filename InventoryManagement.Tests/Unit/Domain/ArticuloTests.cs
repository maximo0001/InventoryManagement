using InventoryManagement.API;
using Xunit;

namespace InventoryManagement.Tests.Unit.Domain;

public class ArticuloTests
{
    // Constructor Tests
    [Fact]
    public void Constructor_ShouldCreateArticle_WhenValuesAreValid()
    {
        // Arrange
        string nombre = "Destornillador";
        decimal precio = 7800;
        int stock = 10;
        
        // Act
        var articulo = new Articulo(nombre, precio, stock);
        
        // Assert
        Assert.Equal(nombre, articulo.Nombre);
        Assert.Equal(precio, articulo.Precio);
        Assert.Equal(stock, articulo.Stock);

    }

    [Fact]
    public void Constructor_ShouldRaiseException_WhenNameIsInvalid()
    {
        Assert.Throws<ArgumentException>(()=> new Articulo("", 100, 0));
    }

    [Fact]
    public void Constructor_ShouldRaiseException_WhenPriceIsZero()
    {
        Assert.Throws<ArgumentException>(()=> new Articulo("Televisor", 0, 0));
    }

    [Fact]
    public void Constructor_ShouldRaiseException_WhenPriceIsNegative()
    {
        Assert.Throws<ArgumentException>(()=> new Articulo("Televisor", -1, 0));
    }

    [Fact]
    public void Constructor_ShouldRaiseException_WhenStockIsNegative()
    {
        Assert.Throws<ArgumentException>(()=> new Articulo("Televisor", 100, -5));
    }

    // ActualizarPrecios tests

    [Fact]
    public void ActualizarPrecio_ShouldChangePrice_WhenPriceIsValid()
    {
        // Given
        var articulo = new Articulo("Televisor", 10, 10);
        decimal nuevoPrecio = 50;
        // When
        articulo.ActualizarPrecio(nuevoPrecio);
        // Then
        Assert.Equal(nuevoPrecio, articulo.Precio);
    }   
    [Fact]
    public void ActualizarPrecios_ShouldRaiseException_WhenPrecioIsZero()
    {
        var articulo = new Articulo("Televisor", 10, 10);
        Assert.Throws<ArgumentException>(()=> articulo.ActualizarPrecio(0));
    }

    [Fact]
    public void ActualizarPrecios_ShouldRaiseException_WhenPrecioIsNegative()
    {

        Articulo articulo = new Articulo("Televisor", 100, 1);
        Assert.Throws<ArgumentException>(()=> articulo.ActualizarPrecio(-1));
        
    }

    // AgregarStock tests
    [Fact]
    public void AgregarStock_ShouldAddStock_WhenStockIsValid()
    {
        // Given
        Articulo articulo = new Articulo("Televisor", 100, 1);
        int newStock = 10;
        int oldStock = articulo.Stock;
        // When
        articulo.AgregarStock(newStock);
        // Then
        Assert.Equal(newStock + oldStock, articulo.Stock);
    }
    [Fact]
    public void AgregarStock_ShouldRaiseException_WhenStockIsNegative()
    {
        var articulo = new Articulo("Televisor", 100, 1);
        Assert.Throws<ArgumentException>(()=> articulo.AgregarStock(-1));
    }
    [Fact]
    public void AgregarStock_ShouldRaiseException_WhenStockIsZero()
    {
        var articulo = new Articulo("Televisor", 100, 1);
        Assert.Throws<ArgumentException>(()=> articulo.AgregarStock(0));
    }

    // RestarStock tests
    [Fact]
    public void RestarStock_ShouldSubstractStock_WhenValueIsValid()
    {
        // Given
        Articulo articulo = new Articulo("Televisor", 100, 10);
        int currentStock = articulo.Stock;
        int toSubstract = 10;
        // When
        articulo.RestarStock(toSubstract);
        // Then
        Assert.Equal(currentStock - toSubstract, articulo.Stock);
    }
    [Fact]
    public void RestarStock_ShouldRaiseException_WhenStockIsInsufficient()
    {
        var articulo = new Articulo("Televisor", 100, 1);  
        Assert.Throws<InvalidOperationException>(()=> articulo.RestarStock(2));
    }

    [Fact]
    public void RestarStock_ShouldRaiseException_WhenValueIsNegative()
    {
        var articulo = new Articulo("Televisor", 100, 1);  
        Assert.Throws<ArgumentException>(()=> articulo.RestarStock(-1));
    }

    [Fact]
    public void RestarStock_ShouldRaiseException_WhenValueIsZero()
    {
        var articulo = new Articulo("Televisor", 100, 1);  
        Assert.Throws<ArgumentException>(()=> articulo.RestarStock(0));
    }
    
    // CambiarNombre tests
    [Fact]
    public void CambiarNombre_ShouldChangeName_WhenValueIsValid()
    {
        // Given
        Articulo articulo = new Articulo("Televisor", 100, 10);
        string nuevoNombre = "TV";
        // When
        articulo.CambiarNombre(nuevoNombre);
        // Then
        Assert.Equal(nuevoNombre, articulo.Nombre);
    }
    [Fact]
    public void CambiarNombre_ShouldRaiseException_WhenValueIsEmpty()
    {
        Articulo articulo = new Articulo("Televisor", 100, 10);
        string nuevoNombre = "";
        
        Assert.Throws<ArgumentException>(()=> articulo.CambiarNombre(nuevoNombre));

    }

}
