using Example.EFCore.Application.Dtos;
using Example.EFCore.Application.Interfaces;

namespace Example.EFCore.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController(IProductosRepository productos) : ControllerBase
    {
        [HttpGet("all")]
        public async Task<ActionResult<IReadOnlyList<ProductoDto>>> GetAll(CancellationToken ct)
        {
            return Ok(await productos.GetAllAsync(ct));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<IReadOnlyList<ProductoDto>>> Get([FromRoute] int id, CancellationToken ct)
        {
            return Ok(await productos.GetByProductoIdAsync(id, ct));
        }

        [HttpPost("add")]
        public async Task<ActionResult<ProductoDto>> Create([FromBody] ProductoCreateDto dto, CancellationToken ct)
        {
            return Ok(await productos.CrearAsync(dto, ct));
        }

        [HttpPut(template: "{id:int}/stock")]
        public async Task<IActionResult> Update(
            [FromRoute] int id,
            [FromQuery] int cantidad,
            [FromQuery] decimal precio,
            CancellationToken ct)
        {
            return await productos.UpdateStockAsync(id, cantidad, precio, ct)
                ? Ok()
                : NotFound(new { message = $"No se encontro producto con Id = {id}" });
        }

        [HttpDelete("{id:int}/delete")]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            return await productos.DeleteProductoAsync(id, ct)
                ? Ok()
                : NotFound(new { message = $"No se encontro producto con Id = {id}" });
        }
    }
}
