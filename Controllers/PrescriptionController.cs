using Microsoft.AspNetCore.Mvc;
using PrescriptionList.Models;

namespace PrescriptionList
{
    public class PrescriptionController : Controller
    {
        private readonly PrescriptionContext _context;

        public PrescriptionController(PrescriptionContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> AddEdit(int? id)
        {
            if (id == null)
                return View(new Prescription { FillStatus = "New", RequestTime = DateTime.Now });

            var prescription = await _context.Prescriptions.FindAsync(id);
            return View(prescription ?? new Prescription());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddEdit(int? id, Prescription prescription)
        {
            if (ModelState.IsValid)
            {
                if (id == null)
                {
                    prescription.RequestTime = DateTime.Now;
                    _context.Add(prescription);
                }
                else
                {
                    _context.Update(prescription);
                    _context.Entry(prescription).Property(p => p.RequestTime).IsModified = false;
                }
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Home");
            }
            return View(prescription);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            return prescription == null ? RedirectToAction("Index") : View(prescription);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var prescription = await _context.Prescriptions.FindAsync(id);
            if (prescription != null)
            {
                _context.Prescriptions.Remove(prescription);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction("Index", "Home");
        }
    }
}
