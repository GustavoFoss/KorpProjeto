using korp_projeto.servico_notaFiscal.Models;

namespace korp_projeto.servico_inventario.Models
{
    public class Invoice
    {
        public int Id { get; set; }
        public string Number { get; set; } = "";
        public string Status { get; set; } = "Open";
        public List<InvoiceItem> Items { get; set; } = new();
    }
}
