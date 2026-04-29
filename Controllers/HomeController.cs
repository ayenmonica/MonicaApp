using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SpendWebApplication.Data;
using SpendWebApplication.Models;
using System.Diagnostics;

namespace SpendSmart.Controllers
{
    
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }
        
        public IActionResult Index() => View();

        public async Task<IActionResult> Expenses()
        {
            var model = await _context.Expenses.ToListAsync();
            return View(model);
        }
        [Authorize]
        public async Task<IActionResult> CreateEditExpense(int? id)
        {
            if (id == null || id == 0)
            {
                return View(new Expenses());
            }

            var expense = await _context.Expenses.FindAsync(id.Value);
            if (expense == null) return NotFound();

            return View(expense);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        [Authorize]
        public async Task<IActionResult> CreateEditExpense(Expenses model)
        {
            if (!ModelState.IsValid) return View(model);

            if (model.Id == 0)
            {
                _context.Expenses.Add(model);
            }
            else
            {
                _context.Expenses.Update(model);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Expenses));
        }

        public async Task<IActionResult> DeleteExpense(int? id)
        {
            if (id == null) return NotFound();

            var expense = await _context.Expenses.FirstOrDefaultAsync(e => e.Id == id.Value);
            if (expense == null) return NotFound();

            return View(expense);
        }

        [HttpPost, ActionName("DeleteExpense")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteExpenseConfirmed(int id)
        {
            var expense = await _context.Expenses.FindAsync(id);
            if (expense != null)
            {
                _context.Expenses.Remove(expense);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Expenses));
        }

        [Authorize]
        public IActionResult Privacy() => View();

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}