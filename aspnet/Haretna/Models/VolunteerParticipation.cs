using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Haretna.Models
{
    public class VolunteerParticipation
    {
        public int VolunteerParticipationId { get; set; }

        [Display(Name = "Volunteer")]
        public int VolunteerId { get; set; }
        public Volunteer? Volunteer { get; set; }

        [Display(Name = "Activity")]
        public int VolunteerActivityId { get; set; }
        public VolunteerActivity? VolunteerActivity { get; set; }

        [Precision(5, 2)]
        [Range(0.5, 24)]
        [Display(Name = "Hours Contributed")]
        public decimal HoursContributed { get; set; }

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
