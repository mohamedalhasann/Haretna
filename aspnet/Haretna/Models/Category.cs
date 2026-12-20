using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Haretna.Models
{
    [Index(nameof(Name), IsUnique = true)]   // no two categories with the same name
    public class Category
    {
        public int CategoryId { get; set; }

        [Required]
        [StringLength(50)]
        [Display(Name = "Category")]
        public string Name { get; set; } = string.Empty;

        [StringLength(250)]
        public string? Description { get; set; }

        public ICollection<IssueReport> IssueReports { get; set; } = new List<IssueReport>();
    }
}
