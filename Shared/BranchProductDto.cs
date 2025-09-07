namespace Shared
{
    public class BranchProductDto
    {
        public Guid BranchId { get; set; }
        public string BranchName { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
    }
}