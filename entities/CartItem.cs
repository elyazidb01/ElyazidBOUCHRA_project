using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class CartItem 
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; } = "";

        public int ProductId { get; set; }          // Id du produit chez DummyJSON

        [Required]
        public string Title { get; set; } = "";

        [Precision(18, 2)]
        public decimal Price { get; set; }

        public string Thumbnail { get; set; } = "";

        public int Quantity { get; set; }
    }
}
