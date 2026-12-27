namespace ElyazidBOUCHRA_MVC.Models
{
    public class ProductListViewModel
    {
        public List<ProductViewModel> Products { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public string? Search { get; set; }
        public string? Category { get; set; }
    }
}
