using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Haretna.Data;
using Haretna.Models;

namespace Haretna.Controllers
{
    [Authorize]
    public class VolunteerActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = _context.VolunteerActivities
                .Include(x => x.IssueReport);
            return View(await items.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerActivity = await _context.VolunteerActivities
                .Include(x => x.IssueReport)
                .FirstOrDefaultAsync(m => m.VolunteerActivityId == id);
            if (volunteerActivity == null)
            {
                return NotFound();
            }

            return View(volunteerActivity);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public IActionResult Create()
        {
            ViewData["IssueReportId"] = new SelectList(_context.IssueReports, "IssueReportId", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Create([Bind("VolunteerActivityId,Title,Description,ActivityDate,MaxVolunteers,IssueReportId")] VolunteerActivity volunteerActivity)
        {
            if (_context.VolunteerActivities.Any(a => a.IssueReportId == volunteerActivity.IssueReportId && a.VolunteerActivityId != volunteerActivity.VolunteerActivityId))
            {
                ModelState.AddModelError("IssueReportId", "This issue report already has a volunteer activity.");
            }
            if (ModelState.IsValid)
            {
                _context.Add(volunteerActivity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["IssueReportId"] = new SelectList(_context.IssueReports, "IssueReportId", "Title", volunteerActivity.IssueReportId);
            return View(volunteerActivity);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerActivity = await _context.VolunteerActivities.FindAsync(id);
            if (volunteerActivity == null)
            {
                return NotFound();
            }
            ViewData["IssueReportId"] = new SelectList(_context.IssueReports, "IssueReportId", "Title", volunteerActivity.IssueReportId);
            return View(volunteerActivity);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int id, [Bind("VolunteerActivityId,Title,Description,ActivityDate,MaxVolunteers,IssueReportId")] VolunteerActivity volunteerActivity)
        {
            if (id != volunteerActivity.VolunteerActivityId)
            {
                return NotFound();
            }

            if (_context.VolunteerActivities.Any(a => a.IssueReportId == volunteerActivity.IssueReportId && a.VolunteerActivityId != volunteerActivity.VolunteerActivityId))
            {
                ModelState.AddModelError("IssueReportId", "This issue report already has a volunteer activity.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(volunteerActivity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VolunteerActivityExists(volunteerActivity.VolunteerActivityId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["IssueReportId"] = new SelectList(_context.IssueReports, "IssueReportId", "Title", volunteerActivity.IssueReportId);
            return View(volunteerActivity);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerActivity = await _context.VolunteerActivities
                .Include(x => x.IssueReport)
                .FirstOrDefaultAsync(m => m.VolunteerActivityId == id);
            if (volunteerActivity == null)
            {
                return NotFound();
            }

            return View(volunteerActivity);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var volunteerActivity = await _context.VolunteerActivities.FindAsync(id);
            if (volunteerActivity != null)
            {
                _context.VolunteerActivities.Remove(volunteerActivity);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VolunteerActivityExists(int id)
        {
            return _context.VolunteerActivities.Any(e => e.VolunteerActivityId == id);
        }
    }
}
