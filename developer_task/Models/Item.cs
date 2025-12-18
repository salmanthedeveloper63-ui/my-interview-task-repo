using System.ComponentModel.DataAnnotations;

namespace developer_task.Models
{
    public class Item
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string? Name { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [Range(0, 999999.99)]
        public decimal Price { get; set; }

        public int Quantity { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

    }
}
