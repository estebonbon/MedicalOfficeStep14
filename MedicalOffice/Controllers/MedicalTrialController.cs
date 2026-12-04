
using MedicalOffice.CustomControllers;
using MedicalOffice.Data;
using MedicalOffice.Models;
using MedicalOffice.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;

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
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create([Bind("ID,TrialName,Patients,CreatedBy,CreatedOn,UpdatedBy,UpdatedOn")] MedicalTrial medicaltrial)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        _context.Add(medicaltrial);
    //        await _context.SaveChangesAsync();
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(medicaltrial);
    //}

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("ID,TrialName")] MedicalTrial medicaltrial)
    {
        try
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicaltrial);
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

        // Decide if we need to send the Validation Errors directly to the client
        if (!ModelState.IsValid && Request.Headers["X-Requested-With"] == "XMLHttpRequest")
        {
            // Was an AJAX request so build a message with all validation errors
            string errorMessage = "";

            foreach (var modelState in ViewData.ModelState.Values)
            {
                foreach (ModelError error in modelState.Errors)
                {
                    errorMessage += error.ErrorMessage + "|";
                }
            }

            // Note: returning a BadRequest results in HTTP Status code 400
            return BadRequest(errorMessage);
        }

        return View(medicaltrial);
    }

    // GET: MEDICALTRIALS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null || _context.MedicalTrials == null)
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
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(int? id, [Bind("ID,TrialName,Patients,CreatedBy,CreatedOn,UpdatedBy,UpdatedOn")] MedicalTrial medicaltrial)
    //{
    //    if (id != medicaltrial.ID)
    //    {
    //        return NotFound();
    //    }

    //    if (ModelState.IsValid)
    //    {
    //        try
    //        {
    //            _context.Update(medicaltrial);
    //            await _context.SaveChangesAsync();
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!MedicalTrialExists(medicaltrial.ID))
    //            {
    //                return NotFound();
    //            }
    //            else
    //            {
    //                throw;
    //            }
    //        }
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(medicaltrial);
    //}
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id)
    {
        var medicaltrialToUpdate = await _context.MedicalTrials
            .FirstOrDefaultAsync(m => m.ID == id);

        //Check that you got it or exist with a not found error
        if (medicaltrialToUpdate == null)
        {
            return NotFound();
        }   

        //Try updating it with the values posted
        if(await TryUpdateModelAsync<MedicalTrial>(medicaltrialToUpdate, "",
            m => m.TrialName))
        {
            try
            {
                await _context.SaveChangesAsync();
                return Redirect(ViewData["returnURL"]?.ToString() ?? "/");
            }
            catch (DbUpdateConcurrencyException)
            {
                if(!MedicalTrialExists(medicaltrialToUpdate.ID))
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
                    msg.ErrMessage = "Unable to save changes. Remember, you cannot have duplicate Medical Trial Names.";
                }
                ModelState.AddModelError(msg.ErrProperty, msg.ErrMessage);
            }
        }
        return View(medicaltrialToUpdate);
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
