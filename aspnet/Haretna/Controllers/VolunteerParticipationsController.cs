using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Haretna.Data;
using Haretna.Models;

namespace Haretna.Controllers
{
    [Authorize]
    public class VolunteerParticipationsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerParticipationsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var items = _context.VolunteerParticipations
                .Include(x => x.Volunteer)
                .Include(x => x.VolunteerActivity);
            return View(await items.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerParticipation = await _context.VolunteerParticipations
                .Include(x => x.Volunteer)
                .Include(x => x.VolunteerActivity)
                .FirstOrDefaultAsync(m => m.VolunteerParticipationId == id);
            if (volunteerParticipation == null)
            {
                return NotFound();
            }

            return View(volunteerParticipation);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public IActionResult Create()
        {
            ViewData["VolunteerId"] = new SelectList(_context.Volunteers, "VolunteerId", "FullName");
            ViewData["VolunteerActivityId"] = new SelectList(_context.VolunteerActivities, "VolunteerActivityId", "Title");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Create([Bind("VolunteerParticipationId,VolunteerId,VolunteerActivityId,HoursContributed,StartDate,EndDate")] VolunteerParticipation volunteerParticipation)
        {
            if (volunteerParticipation.EndDate < volunteerParticipation.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date must be on or after Start Date.");
            }
            if (ModelState.IsValid)
            {
                _context.Add(volunteerParticipation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["VolunteerId"] = new SelectList(_context.Volunteers, "VolunteerId", "FullName", volunteerParticipation.VolunteerId);
            ViewData["VolunteerActivityId"] = new SelectList(_context.VolunteerActivities, "VolunteerActivityId", "Title", volunteerParticipation.VolunteerActivityId);
            return View(volunteerParticipation);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerParticipation = await _context.VolunteerParticipations.FindAsync(id);
            if (volunteerParticipation == null)
            {
                return NotFound();
            }
            ViewData["VolunteerId"] = new SelectList(_context.Volunteers, "VolunteerId", "FullName", volunteerParticipation.VolunteerId);
            ViewData["VolunteerActivityId"] = new SelectList(_context.VolunteerActivities, "VolunteerActivityId", "Title", volunteerParticipation.VolunteerActivityId);
            return View(volunteerParticipation);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int id, [Bind("VolunteerParticipationId,VolunteerId,VolunteerActivityId,HoursContributed,StartDate,EndDate")] VolunteerParticipation volunteerParticipation)
        {
            if (id != volunteerParticipation.VolunteerParticipationId)
            {
                return NotFound();
            }

            if (volunteerParticipation.EndDate < volunteerParticipation.StartDate)
            {
                ModelState.AddModelError("EndDate", "End Date must be on or after Start Date.");
            }
            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(volunteerParticipation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VolunteerParticipationExists(volunteerParticipation.VolunteerParticipationId))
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
            ViewData["VolunteerId"] = new SelectList(_context.Volunteers, "VolunteerId", "FullName", volunteerParticipation.VolunteerId);
            ViewData["VolunteerActivityId"] = new SelectList(_context.VolunteerActivities, "VolunteerActivityId", "Title", volunteerParticipation.VolunteerActivityId);
            return View(volunteerParticipation);
        }

        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var volunteerParticipation = await _context.VolunteerParticipations
                .Include(x => x.Volunteer)
                .Include(x => x.VolunteerActivity)
                .FirstOrDefaultAsync(m => m.VolunteerParticipationId == id);
            if (volunteerParticipation == null)
            {
                return NotFound();
            }

            return View(volunteerParticipation);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var volunteerParticipation = await _context.VolunteerParticipations.FindAsync(id);
            if (volunteerParticipation != null)
            {
                _context.VolunteerParticipations.Remove(volunteerParticipation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VolunteerParticipationExists(int id)
        {
            return _context.VolunteerParticipations.Any(e => e.VolunteerParticipationId == id);
        }
    }
}
