using System.ComponentModel.DataAnnotations;

namespace ElyazidBOUCHRA_MVC.entities
{
    public class Base
    {
        public int Id { get; set; }
        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime DeletedAt { get; set; }
    }
}
