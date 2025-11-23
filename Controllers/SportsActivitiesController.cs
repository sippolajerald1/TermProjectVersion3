using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TermProject.Models;

namespace TermProject.Controllers
{
    public class SportsActivitiesController : Controller
    {
        private readonly WinterContext _context;

        public SportsActivitiesController(WinterContext context)
        {
            _context = context;
        }

        // GET: SportsActivities
        public async Task<IActionResult> Index()
        {
            return View(await _context.SportsActivity.ToListAsync());
        }

        // GET: SportsActivities/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var SportsActivity = await _context.SportsActivity
                .FirstOrDefaultAsync(m => m.Id == id);
            if (SportsActivity == null)
            {
                return NotFound();
            }

            return View(SportsActivity);
        }

        // GET: SportsActivities/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SportsActivities/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivity SportsActivity)
        {
            if (ModelState.IsValid)
            {
                _context.Add(SportsActivity);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(SportsActivity);
        }

        // GET: SportsActivities/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var sportsActivities = await _context.SportsActivity.FindAsync(id);
            if (sportsActivities == null)
            {
                return NotFound();
            }
            return View(sportsActivities);
        }

        // POST: SportsActivities/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,SportActivity,EquipmentType,EquipmentAmount,NumberOfPlayers,NumberOfTeams,Organizations,PracticeTime")] SportsActivity SportsActivity)
        {
            if (id != SportsActivity.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(SportsActivity);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SportsActivityExists(SportsActivity.Id))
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
            return View(SportsActivity);
        }

        // GET: SportsActivities/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var SportsActivity = await _context.SportsActivity
                .FirstOrDefaultAsync(m => m.Id == id);
            if (SportsActivity == null)
            {
                return NotFound();
            }

            return View(SportsActivity);
        }

        // POST: SportsActivities/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var SportsActivity = await _context.SportsActivity.FindAsync(id);
            if (SportsActivity != null)
            {
                _context.SportsActivity.Remove(SportsActivity);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SportsActivityExists(int id)
        {
            return _context.SportsActivity.Any(e => e.Id == id);
        }
    }
}
