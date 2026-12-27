namespace ElyazidBOUCHRA_MVC.Models
{
    public class ProductViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public string Thumbnail { get; set; } = "";
        public bool InStock { get; set; }
    }
}
