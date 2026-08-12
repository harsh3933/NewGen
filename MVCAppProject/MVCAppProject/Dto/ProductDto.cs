namespace MVCAppProject.Dto
{
    public class ProductDto
    {
        public int Id { get; set; }

        public string ProductName { get; set; }

        public string Description { get; set; }

        public decimal Price { get; set; } = 0.00m;

        public string Colour { get; set; } = null!;
    }
}
