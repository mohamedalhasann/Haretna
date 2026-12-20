using Haretna.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Haretna.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Neighborhood> Neighborhoods { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<IssueReport> IssueReports { get; set; }
        public DbSet<VolunteerActivity> VolunteerActivities { get; set; }
        public DbSet<Volunteer> Volunteers { get; set; }
        public DbSet<VolunteerParticipation> VolunteerParticipations { get; set; }
    }
}
