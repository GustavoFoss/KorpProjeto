namespace korp_projeto.servico_inventario.Models
{
    public class Produto
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public decimal Price { get; set; }
        public int Quantity { get; set; }
    }
}
