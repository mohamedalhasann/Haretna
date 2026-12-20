using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Haretna.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Volunteer
    {
        public int VolunteerId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [Phone]
        [RegularExpression(@"^07[789]\d{7}$", ErrorMessage = "Enter a Jordanian mobile number, e.g. 0791234567")]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Neighborhood")]
        public int? NeighborhoodId { get; set; }
        public Neighborhood? Neighborhood { get; set; }

        public ICollection<VolunteerParticipation> VolunteerParticipations { get; set; } = new List<VolunteerParticipation>();
    }
}
