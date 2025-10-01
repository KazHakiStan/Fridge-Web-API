namespace Fridge_Web_API.Model
{
    public class Fridge
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public Guid ModelId { get; set; }
        public FridgeModel? Model { get; set; }
        public string? OwnerName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public ICollection<FridgeProduct> FridgeProducts { get; set; } = new List<FridgeProduct>();
    }
}
