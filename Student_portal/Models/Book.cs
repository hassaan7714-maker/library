
using System.ComponentModel.DataAnnotations;

namespace Student_portal.Models
{
    public class Book
    {
        [Required]
        [Key]
        public int BookId { get; set; }

        [Required]
        public string? BookTitle { get; set; }
    }
}

