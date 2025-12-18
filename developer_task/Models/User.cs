using System.ComponentModel.DataAnnotations;

namespace developer_task.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }

        [Required]
        public string? PasswordHash { get; set; }

        [StringLength(100)]
        public string? Name { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation property
        public ICollection<Item> Items { get; set; }
    }
}
