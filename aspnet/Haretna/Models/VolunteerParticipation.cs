using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Haretna.Models
{
    // Explicit join entity between Volunteer and VolunteerActivity
    public class VolunteerParticipation
    {
        public int VolunteerParticipationId { get; set; }   // its own primary key

        [Display(Name = "Volunteer")]
        public int VolunteerId { get; set; }
        public Volunteer? Volunteer { get; set; }

        [Display(Name = "Activity")]
        public int VolunteerActivityId { get; set; }
        public VolunteerActivity? VolunteerActivity { get; set; }

        // Numeric business value
        [Precision(5, 2)]
        [Range(0.5, 24)]
        [Display(Name = "Hours Contributed")]
        public decimal HoursContributed { get; set; }

        // Participation period
        [DataType(DataType.Date)]
        [Display(Name = "Start Date")]
        [Column(TypeName = "date")]
        public DateTime StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "End Date")]
        [Column(TypeName = "date")]
        public DateTime EndDate { get; set; }
    }
}
