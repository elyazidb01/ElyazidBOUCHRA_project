using System.ComponentModel.DataAnnotations;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class Category : Base
    {
        

        public ICollection<Product> Products { get; set; } = new List<Product>();
    }
}
