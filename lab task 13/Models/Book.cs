using System.ComponentModel.DataAnnotations;

namespace lab_task_13.Models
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
