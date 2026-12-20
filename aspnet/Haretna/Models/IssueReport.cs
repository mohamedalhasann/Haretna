using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Haretna.Models
{
    public class IssueReport
    {
        public int IssueReportId { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 5)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Display(Name = "Location / Landmark")]
        public string Location { get; set; } = string.Empty;

        public ReportStatus Status { get; set; } = ReportStatus.Open;

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [Display(Name = "Reported On")]
        [Column(TypeName = "date")]
        public DateTime ReportedDate { get; set; } = DateTime.Today;

        // Many reports belong to one neighborhood
        [Display(Name = "Neighborhood")]
        public int NeighborhoodId { get; set; }
        public Neighborhood? Neighborhood { get; set; }

        // Many reports belong to one category
        [Display(Name = "Category")]
        public int CategoryId { get; set; }
        public Category? Category { get; set; }

        // One-to-one: a report may have at most one volunteer activity
        public VolunteerActivity? VolunteerActivity { get; set; }
    }
}
