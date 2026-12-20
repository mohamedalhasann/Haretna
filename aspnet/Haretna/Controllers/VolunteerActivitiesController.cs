using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Haretna.Data;
using Haretna.Models;

namespace Haretna.Controllers
{
    [Authorize]   // every page needs a signed-in user
    public class VolunteerActivitiesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerActivitiesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: VolunteerActivities
        public async Task<IActionResult> Index()
        {
            var items = _context.VolunteerActivities
                .Include(x => x.IssueReport);
            return View(await items.ToListAsync());
        }

        // GET: VolunteerActivities/Details/5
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

        // GET: VolunteerActivities/Create
        [Authorize(Roles = "Admin,Coordinator")]
        public IActionResult Create()
        {
            ViewData["IssueReportId"] = new SelectList(_context.IssueReports, "IssueReportId", "Title");
            return View();
        }

        // POST: VolunteerActivities/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Create([Bind("VolunteerActivityId,Title,Description,ActivityDate,MaxVolunteers,IssueReportId")] VolunteerActivity volunteerActivity)
        {
            // One-to-one: an issue report can have only one volunteer activity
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

        // GET: VolunteerActivities/Edit/5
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

        // POST: VolunteerActivities/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int id, [Bind("VolunteerActivityId,Title,Description,ActivityDate,MaxVolunteers,IssueReportId")] VolunteerActivity volunteerActivity)
        {
            if (id != volunteerActivity.VolunteerActivityId)
            {
                return NotFound();
            }

            // One-to-one: an issue report can have only one volunteer activity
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

        // GET: VolunteerActivities/Delete/5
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

        // POST: VolunteerActivities/Delete/5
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
