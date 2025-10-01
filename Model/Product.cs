namespace Fridge_Web_API.Model
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int DefaultQuantity { get; set; }
        public string? ImageUrl { get; set; }
        public ICollection<FridgeProduct> FridgeProducts { get; set; } = new List<FridgeProduct>();
    }
}
