
using MedicalOffice.CustomControllers;
using MedicalOffice.Data;
using MedicalOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin,Supervisor")]
public class ConditionController : LookupsController
{

    private readonly MedicalOfficeContext _context;

    public ConditionController(MedicalOfficeContext context)
    {
        _context = context;
    }

    // GET: CONDITIONS
    public IActionResult Index()
    {
        return Redirect(ViewData["returnURL"]?.ToString() ?? "/"); // ?? Is a fallback url
    }

    // GET: CONDITIONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condition = await _context.Conditions
            .FirstOrDefaultAsync(m => m.ID == id);
        if (condition == null)
        {
            return NotFound();
        }

        return View(condition);
    }

    // GET: CONDITIONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CONDITIONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,ConditionName,PatientConditions")] Condition condition)
    {
        if (ModelState.IsValid)
        {
            _context.Add(condition);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(condition);
    }

    // GET: CONDITIONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condition = await _context.Conditions.FindAsync(id);
        if (condition == null)
        {
            return NotFound();
        }
        return View(condition);
    }

    // POST: CONDITIONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,ConditionName,PatientConditions")] Condition condition)
    {
        if (id != condition.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(condition);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ConditionExists(condition.ID))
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
        return View(condition);
    }

    // GET: CONDITIONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var condition = await _context.Conditions
            .FirstOrDefaultAsync(m => m.ID == id);
        if (condition == null)
        {
            return NotFound();
        }

        return View(condition);
    }

    // POST: CONDITIONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var condition = await _context.Conditions.FindAsync(id);
        if (condition != null)
        {
            _context.Conditions.Remove(condition);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool ConditionExists(int? id)
    {
        return _context.Conditions.Any(e => e.ID == id);
    }
}
