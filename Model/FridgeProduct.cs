namespace Fridge_Web_API.Model
{
    public class FridgeProduct
    {
        public Guid Id { get; set; }
        public Guid FridgeId { get; set; }
        public Fridge? Fridge { get; set; }
        public Guid ProductId { get; set; }
        public Product? Product { get; set; }
        public int Quantity { get; set; }
    }
}
