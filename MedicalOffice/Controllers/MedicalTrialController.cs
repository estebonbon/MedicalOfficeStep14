
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalOffice.Models;
using MedicalOffice.Data;
using MedicalOffice.CustomControllers;

public class MedicalTrialController : LookupsController
{
    private readonly MedicalOfficeContext _context;

    public MedicalTrialController(MedicalOfficeContext context)
    {
        _context = context;
    }

    // GET: MEDICALTRIALS
    public IActionResult Index()
    {
        return Redirect(ViewData["returnURL"]?.ToString() ?? "/"); // ?? Is a fallback url
    }

    // GET: MEDICALTRIALS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var medicaltrial = await _context.MedicalTrials
            .FirstOrDefaultAsync(m => m.ID == id);
        if (medicaltrial == null)
        {
            return NotFound();
        }

        return View(medicaltrial);
    }

    // GET: MEDICALTRIALS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: MEDICALTRIALS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,TrialName,Patients,CreatedBy,CreatedOn,UpdatedBy,UpdatedOn")] MedicalTrial medicaltrial)
    {
        if (ModelState.IsValid)
        {
            _context.Add(medicaltrial);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(medicaltrial);
    }

    // GET: MEDICALTRIALS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var medicaltrial = await _context.MedicalTrials.FindAsync(id);
        if (medicaltrial == null)
        {
            return NotFound();
        }
        return View(medicaltrial);
    }

    // POST: MEDICALTRIALS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,TrialName,Patients,CreatedBy,CreatedOn,UpdatedBy,UpdatedOn")] MedicalTrial medicaltrial)
    {
        if (id != medicaltrial.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(medicaltrial);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!MedicalTrialExists(medicaltrial.ID))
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
        return View(medicaltrial);
    }

    // GET: MEDICALTRIALS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var medicaltrial = await _context.MedicalTrials
            .FirstOrDefaultAsync(m => m.ID == id);
        if (medicaltrial == null)
        {
            return NotFound();
        }

        return View(medicaltrial);
    }

    // POST: MEDICALTRIALS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var medicaltrial = await _context.MedicalTrials.FindAsync(id);
        if (medicaltrial != null)
        {
            _context.MedicalTrials.Remove(medicaltrial);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool MedicalTrialExists(int? id)
    {
        return _context.MedicalTrials.Any(e => e.ID == id);
    }
}
