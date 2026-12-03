
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MedicalOffice.Models;
using MedicalOffice.Data;
using MedicalOffice.CustomControllers;

public class AppointmentReasonController : LookupsController
{
    private readonly MedicalOfficeContext _context;

    public AppointmentReasonController(MedicalOfficeContext context)
    {
        _context = context;
    }

    // GET: APPOINTMENTREASONS
    public IActionResult Index()    
    {
        return Redirect(ViewData["returnURL"]?.ToString() ?? "/"); // ?? Is a fallback url
    }

    // GET: APPOINTMENTREASONS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointmentreason = await _context.AppointmentReasons
            .FirstOrDefaultAsync(m => m.ID == id);
        if (appointmentreason == null)
        {
            return NotFound();
        }

        return View(appointmentreason);
    }

    // GET: APPOINTMENTREASONS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: APPOINTMENTREASONS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,ReasonName,Appointments")] AppointmentReason appointmentreason)
    {
        if (ModelState.IsValid)
        {
            _context.Add(appointmentreason);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(appointmentreason);
    }

    // GET: APPOINTMENTREASONS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointmentreason = await _context.AppointmentReasons.FindAsync(id);
        if (appointmentreason == null)
        {
            return NotFound();
        }
        return View(appointmentreason);
    }

    // POST: APPOINTMENTREASONS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,ReasonName,Appointments")] AppointmentReason appointmentreason)
    {
        if (id != appointmentreason.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(appointmentreason);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AppointmentReasonExists(appointmentreason.ID))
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
        return View(appointmentreason);
    }

    // GET: APPOINTMENTREASONS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var appointmentreason = await _context.AppointmentReasons
            .FirstOrDefaultAsync(m => m.ID == id);
        if (appointmentreason == null)
        {
            return NotFound();
        }

        return View(appointmentreason);
    }

    // POST: APPOINTMENTREASONS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var appointmentreason = await _context.AppointmentReasons.FindAsync(id);
        if (appointmentreason != null)
        {
            _context.AppointmentReasons.Remove(appointmentreason);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AppointmentReasonExists(int? id)
    {
        return _context.AppointmentReasons.Any(e => e.ID == id);
    }
}
