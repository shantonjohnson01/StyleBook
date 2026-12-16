
using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace StyleBook.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        public DateTime DateRegistered { get; set; } = DateTime.UtcNow;

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}
