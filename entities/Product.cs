using System.ComponentModel.DataAnnotations.Schema;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class Product : Base
    {
        public string Title { get; set; } = "";
        [Column(TypeName = "decimal(18,2)")]
        public decimal Price { get; set; }

        public int Stock { get; set; }

        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public string Thumbnail { get; set; } = "";
    }
}
