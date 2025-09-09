namespace Shared
    {
    public class CartItemDto
        {
        public Guid ProductId { get; set; }
        public Guid BranchId { get; set; }
        public string ProductName { get; set; }
        public string PictureUrl { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        }
    }