using System.ComponentModel.DataAnnotations;

namespace Haretna.Models
{
    public enum ReportStatus
    {
        Open,
        [Display(Name = "In Progress")]
        InProgress,
        Resolved
    }
}
