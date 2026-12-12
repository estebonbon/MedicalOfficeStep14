
using MedicalOffice.CustomControllers;
using MedicalOffice.Data;
using MedicalOffice.Models;
using MedicalOffice.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

[Authorize(Roles = "Admin,Supervisor")]
public class SpecialtyController : LookupsController
{

    private readonly MedicalOfficeContext _context;

    public SpecialtyController(MedicalOfficeContext context)
    {
        _context = context;
    }

    // GET: SPECIALTYS
    public IActionResult Index()
    {
        return Redirect(ViewData["returnURL"]?.ToString() ?? "/"); // ?? Is a fallback url
    }

    // GET: SPECIALTYS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var specialty = await _context.Specialties
            .FirstOrDefaultAsync(m => m.ID == id);
        if (specialty == null)
        {
            return NotFound();
        }

        return View(specialty);
    }

    // GET: SPECIALTYS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: SPECIALTYS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,SpecialtyName")] Specialty specialty)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(specialty);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
        }
        catch (DbUpdateException dex)
        {
            ExceptionMessageVM msg = new();

            if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed"))
            {
                msg.ErrProperty = "TrialName";
                msg.ErrMessage = "Unable to save changes. " +
                    "Remember, you cannot have duplicate Medical Trial Names.";
            }

            ModelState.AddModelError(msg.ErrProperty, msg.ErrMessage);
        }

        //Decide if we need to send the Validation Errors directly to the client
        if (!ModelState.IsValid && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            //Was an AJAX request so build a message with all validation errors
            string errorMessage = "";
            foreach (var modelState in ViewData.ModelState.Values)
            {
                foreach (ModelError error in modelState.Errors)
                {
                    errorMessage += error.ErrorMessage + "|";
                }
            }
            //Note: returning a BadRequest results in HTTP Status code 400
            return BadRequest(errorMessage);
        }
        return View(specialty);
    }

    // GET: SPECIALTYS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var specialty = await _context.Specialties.FindAsync(id);
        if (specialty == null)
        {
            return NotFound();
        }
        return View(specialty);
    }

    // POST: SPECIALTYS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("ID,SpecialtyName,DoctorSpecialties")] Specialty specialty)
    {
        if (id != specialty.ID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(specialty);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SpecialtyExists(specialty.ID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            catch (DbUpdateException dex)
            {
                ExceptionMessageVM msg = new();

                if (dex.GetBaseException().Message.Contains("UNIQUE constraint failed"))
                {
                    msg.ErrProperty = "TrialName";
                    msg.ErrMessage = "Unable to save changes. " +
                        "Remember, you cannot have duplicate Medical Trial Names.";
                }

                ModelState.AddModelError(msg.ErrProperty, msg.ErrMessage);
            }
            return RedirectToAction(nameof(Index));
        }
        return View(specialty);
    }

    // GET: SPECIALTYS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var specialty = await _context.Specialties
            .FirstOrDefaultAsync(m => m.ID == id);
        if (specialty == null)
        {
            return NotFound();
        }

        return View(specialty);
    }

    // POST: SPECIALTYS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var specialty = await _context.Specialties.FindAsync(id);
        if (specialty != null)
        {
            _context.Specialties.Remove(specialty);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool SpecialtyExists(int? id)
    {
        return _context.Specialties.Any(e => e.ID == id);
    }
}
