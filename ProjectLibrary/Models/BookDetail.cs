using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProjectLibrary.Models
{
    public class BookDetail
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required, StringLength(35)]
        public string BookName { get; set; }
        [Required, StringLength(35)]
        public string Genre { get; set; }

        public bool AvailabilityStatus { get; set; } = true;
    }
}
