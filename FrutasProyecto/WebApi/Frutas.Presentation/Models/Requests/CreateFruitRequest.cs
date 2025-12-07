namespace Frutas.Presentation.Models.Requests
{
    public class CreateFruitRequest
    {
        public required string Name { get; set; }
        public string? Color { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}
