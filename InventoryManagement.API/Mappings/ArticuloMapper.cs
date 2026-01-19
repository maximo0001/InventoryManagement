using InventoryManagement.API.DTOs;

namespace InventoryManagement.API;

public class ArticuloMapper
{
    public static Articulo ToEntity(ArticuloRequestDto dto)
    {
        return new Articulo( dto.Nombre, dto.Precio, dto.Stock );

    }

    public static ArticuloResponseDto ToResponseDto(Articulo articulo)
    {
        return new ArticuloResponseDto
        {
            Id = articulo.Id,
            Nombre = articulo.Nombre,
            Precio = articulo.Precio,
            Stock = articulo.Stock
        };
    }
}