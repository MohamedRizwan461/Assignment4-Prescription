using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PrescriptionList.Models;

namespace PrescriptionList
{
    public class HomeController : Controller
    {
        private readonly PrescriptionContext _context;

        public HomeController(PrescriptionContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var prescriptions = await _context.Prescriptions.ToListAsync();
            return View(prescriptions);
        }
    }
}
