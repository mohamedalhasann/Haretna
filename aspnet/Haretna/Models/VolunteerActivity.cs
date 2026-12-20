using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Haretna.Models
{
    public class VolunteerActivity
    {
        public int VolunteerActivityId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Activity")]
        public string Title { get; set; } = string.Empty;

        [StringLength(500)]
        [DataType(DataType.MultilineText)]
        public string? Description { get; set; }

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Activity Date")]
        [Column(TypeName = "date")]
        public DateTime ActivityDate { get; set; }

        [Range(1, 200)]
        [Display(Name = "Max Volunteers")]
        public int MaxVolunteers { get; set; }

        // One-to-one: each activity resolves exactly one issue report
        [Display(Name = "Issue Report")]
        public int IssueReportId { get; set; }
        public IssueReport? IssueReport { get; set; }

        // Many-to-many with Volunteer through VolunteerParticipation
        public ICollection<VolunteerParticipation> VolunteerParticipations { get; set; } = new List<VolunteerParticipation>();
    }
}
