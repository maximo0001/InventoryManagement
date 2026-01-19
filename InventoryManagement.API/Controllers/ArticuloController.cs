using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagement.API.DTOs;
using InventoryManagement.API.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Logging;

namespace InventoryManagement.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArticuloController : ControllerBase
    {
        private readonly IArticuloService _service;
        public ArticuloController (IArticuloService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<IActionResult> Create(ArticuloRequestDto dto)
        {
            await _service.CrearAsync(dto.Nombre, dto.Precio, dto.Stock);
            return Ok();
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var articulos = await _service.GetAll();
            return Ok(articulos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            
            var articulo = await _service.GetById(id);
            return Ok(articulo);
            
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {        
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpPut("{id}/nombre")]
        public async Task<IActionResult> CambiarNombre(int id, CambiarNombreDto dto)
        {
            await _service.CambiarNombreAsync(id, dto.Nombre);
            return NoContent();
        }

        [HttpPut("{id}/precio")]
        public async Task<IActionResult> ActualizarPrecio(int id, PrecioDto dto)
        {
            await _service.ActualizarPrecioAsync(id, dto.Precio);
            return NoContent();
        }

        [HttpPut("{id}/stock/restar")]
        public async Task<IActionResult> RestarStock(int id, StockDto dto)
        {
            await _service.RestarStockAsync(id, dto.Stock);
            return NoContent();
        }
        
        [HttpPut("{id}/stock/agregar")]
        public async Task<IActionResult> AgregarrStock(int id, StockDto dto)
        {
            await _service.AgregarStockAsync(id, dto.Stock);
            return NoContent();
        }
    }
}