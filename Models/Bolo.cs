namespace MinhaAPI.Models
{
    public class Bolo
    {
        public int Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Sabor { get; set; } = string.Empty;
        public decimal Preco { get; set; }
    }
}