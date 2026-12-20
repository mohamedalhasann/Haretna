using System.ComponentModel.DataAnnotations;

namespace Haretna.Models
{
    public class Neighborhood
    {
        public int NeighborhoodId { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Neighborhood")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        public ICollection<IssueReport> IssueReports { get; set; } = new List<IssueReport>();
        public ICollection<Volunteer> Volunteers { get; set; } = new List<Volunteer>();
    }
}
