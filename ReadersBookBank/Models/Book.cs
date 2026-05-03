using System.ComponentModel.DataAnnotations;

namespace ReadersBookBank.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [Required, StringLength(50)]
        public string BookName { get; set; }
        [Required, StringLength(20)]
        public string Genre { get; set; }
        [Required]
        public bool AvailabilityStatus { get; set; } = true;

    }
}
