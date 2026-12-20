using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Haretna.Data;
using Haretna.Models;

namespace Haretna.Controllers
{
    [Authorize]   // every page needs a signed-in user
    public class IssueReportsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public IssueReportsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: IssueReports  (optional filters by category, neighborhood and status)
        public async Task<IActionResult> Index(int? categoryId, int? neighborhoodId, ReportStatus? status)
        {
            var items = _context.IssueReports
                .Include(x => x.Neighborhood)
                .Include(x => x.Category)
                .AsQueryable();

            if (categoryId != null)
                items = items.Where(r => r.CategoryId == categoryId);
            if (neighborhoodId != null)
                items = items.Where(r => r.NeighborhoodId == neighborhoodId);
            if (status != null)
                items = items.Where(r => r.Status == status);

            // Lists for the filter drop-downs, keeping the current choice selected
            ViewData["CategoryFilter"] = new SelectList(_context.Categories, "CategoryId", "Name", categoryId);
            ViewData["NeighborhoodFilter"] = new SelectList(_context.Neighborhoods, "NeighborhoodId", "Name", neighborhoodId);
            ViewData["StatusFilter"] = new SelectList(Enum.GetValues<ReportStatus>(), status);

            return View(await items.ToListAsync());
        }

        // GET: IssueReports/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueReport = await _context.IssueReports
                .Include(x => x.Neighborhood)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(m => m.IssueReportId == id);
            if (issueReport == null)
            {
                return NotFound();
            }

            return View(issueReport);
        }

        // GET: IssueReports/Create
        [Authorize(Roles = "Admin,Coordinator")]
        public IActionResult Create()
        {
            ViewData["NeighborhoodId"] = new SelectList(_context.Neighborhoods, "NeighborhoodId", "Name");
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name");
            return View();
        }

        // POST: IssueReports/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Create([Bind("IssueReportId,Title,Description,Location,Status,ReportedDate,NeighborhoodId,CategoryId")] IssueReport issueReport)
        {
            if (ModelState.IsValid)
            {
                _context.Add(issueReport);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["NeighborhoodId"] = new SelectList(_context.Neighborhoods, "NeighborhoodId", "Name", issueReport.NeighborhoodId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", issueReport.CategoryId);
            return View(issueReport);
        }

        // GET: IssueReports/Edit/5
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueReport = await _context.IssueReports.FindAsync(id);
            if (issueReport == null)
            {
                return NotFound();
            }
            ViewData["NeighborhoodId"] = new SelectList(_context.Neighborhoods, "NeighborhoodId", "Name", issueReport.NeighborhoodId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", issueReport.CategoryId);
            return View(issueReport);
        }

        // POST: IssueReports/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Edit(int id, [Bind("IssueReportId,Title,Description,Location,Status,ReportedDate,NeighborhoodId,CategoryId")] IssueReport issueReport)
        {
            if (id != issueReport.IssueReportId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(issueReport);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!IssueReportExists(issueReport.IssueReportId))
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
            ViewData["NeighborhoodId"] = new SelectList(_context.Neighborhoods, "NeighborhoodId", "Name", issueReport.NeighborhoodId);
            ViewData["CategoryId"] = new SelectList(_context.Categories, "CategoryId", "Name", issueReport.CategoryId);
            return View(issueReport);
        }

        // GET: IssueReports/Delete/5
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var issueReport = await _context.IssueReports
                .Include(x => x.Neighborhood)
                .Include(x => x.Category)
                .FirstOrDefaultAsync(m => m.IssueReportId == id);
            if (issueReport == null)
            {
                return NotFound();
            }

            return View(issueReport);
        }

        // POST: IssueReports/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin,Coordinator")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var issueReport = await _context.IssueReports.FindAsync(id);
            if (issueReport != null)
            {
                _context.IssueReports.Remove(issueReport);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool IssueReportExists(int id)
        {
            return _context.IssueReports.Any(e => e.IssueReportId == id);
        }
    }
}
