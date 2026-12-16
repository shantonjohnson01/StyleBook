
using System.ComponentModel.DataAnnotations;

namespace StyleBook.Models
{
    public class Stylist
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [StringLength(100)]
        public string Specialty { get; set; } = string.Empty;

        [StringLength(500)]
        public string Biography { get; set; } = string.Empty;

        [StringLength(255)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}
