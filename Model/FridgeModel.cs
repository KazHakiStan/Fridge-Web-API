namespace Fridge_Web_API.Model
{
    public class FridgeModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public int Year { get; set; }
        public string? Description { get; set; }
        public ICollection<Fridge> Fridges { get; set; } = new List<Fridge>();
    }
}
