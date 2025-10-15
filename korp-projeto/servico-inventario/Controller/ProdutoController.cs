using korp_projeto.servico_inventario.Data;
using korp_projeto.servico_inventario.Models;
using Microsoft.AspNetCore.Mvc;

namespace korp_projeto.servico_inventario.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProdutoController : ControllerBase
    {
        private readonly InventoryContext _context;

        public ProdutoController(InventoryContext context) => _context = context;

        [HttpGet]
        public IActionResult GetAll() => Ok(_context.Products.ToList());

        [HttpPost]
        public IActionResult Create(Produto product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return Ok(product);
        }

        [HttpPost("decrement")]
        public IActionResult Decrement([FromBody] Produto product)
        {
            var dbProd = _context.Products.Find(product.Id);
            if (dbProd == null) return NotFound();
            if (dbProd.Quantity < product.Quantity) return BadRequest("Estoque insuficiente");

            dbProd.Quantity -= product.Quantity;
            _context.SaveChanges();
            return Ok();
        }

        [HttpPost("compensate")]
        public IActionResult Compensate([FromBody] Produto product)
        {
            var dbProd = _context.Products.Find(product.Id);
            if (dbProd == null) return NotFound();

            dbProd.Quantity += product.Quantity;
            _context.SaveChanges();
            return Ok();
        }
    }
}
