using korp_projeto.servico_inventario.Data;
using korp_projeto.servico_inventario.Models;
using korp_projeto.servico_notaFiscal.Models;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace korp_projeto.servico_inventario.Controller
{
 
        [ApiController]
        [Route("[controller]")]
        public class InvoicesController : ControllerBase
        {
            private readonly BillingContext _context;
            private readonly HttpClient _http;

            public InvoicesController(BillingContext context, IHttpClientFactory factory)
            {
                _context = context;
                _http = factory.CreateClient("inventory");
            }

            [HttpGet]
            public IActionResult GetAll() => Ok(_context.Invoices.ToList());

            [HttpPost]
            public IActionResult Create(Invoice invoice)
            {
                _context.Invoices.Add(invoice);
                _context.SaveChanges();
                return Ok(invoice);
            }

            [HttpPost("{id}/print")]
            public async Task<IActionResult> PrintInvoice(int id)
            {
                var invoice = _context.Invoices.Find(id);
                if (invoice == null) return NotFound();
                if (invoice.Status != "Open") return BadRequest("Nota já fechada");

                try
                {
                    foreach (var item in invoice.Items)
                    {
                        var resp = await _http.PostAsync("api/products/decrement",
                            new StringContent(JsonSerializer.Serialize(new { Id = item.ProductId, Quantity = item.Quantity }),
                            System.Text.Encoding.UTF8, "application/json"));

                        if (!resp.IsSuccessStatusCode)
                        {
                            await Compensate(invoice.Items.Cast<korp_projeto.servico_notaFiscal.Models.InvoiceItem>().ToList());
                            invoice.Status = "Failed";
                            _context.SaveChanges();
                            return BadRequest("Falha ao debitar estoque");
                        }
                    }

                    invoice.Status = "Closed";
                    _context.SaveChanges();
                    return Ok("Nota impressa com sucesso!");
                }
                catch
                {
                    await Compensate(invoice.Items.Cast<korp_projeto.servico_notaFiscal.Models.InvoiceItem>().ToList());
                    invoice.Status = "Failed";
                    _context.SaveChanges();
                    return StatusCode(500, "Erro ao imprimir nota");
                }
            }

            private async Task Compensate(List<korp_projeto.servico_notaFiscal.Models.InvoiceItem> items)
            {
                foreach (var item in items)
                {
                    await _http.PostAsync("api/products/compensate",
                        new StringContent(JsonSerializer.Serialize(new { Id = item.ProductId, Quantity = item.Quantity }),
                        System.Text.Encoding.UTF8, "application/json"));
                }
            }
        }
    }
