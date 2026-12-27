using System.ComponentModel.DataAnnotations.Schema;

namespace ElyazidBOUCHRA_MVC.entities
{
    public enum OrderStatus
    {
        Pending,
        Paid,
        Shipped,
        Delivered,
        Cancelled
    }
    public class Order : Base
    {
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;

        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public int CustomerId { get; set; }
        public Customer? Customer { get; set; }

        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    }
}
