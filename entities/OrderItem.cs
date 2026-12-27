using System.ComponentModel.DataAnnotations.Schema;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class OrderItem : Base
    {
     

        public int Quantity { get; set; }

        // Prix au moment de l'achat (le prix du produit peut changer ensuite)
        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        public int OrderId { get; set; }
        public Order? Order { get; set; }

        public int ProductId { get; set; }
        public Product? Product { get; set; }
    }
}
