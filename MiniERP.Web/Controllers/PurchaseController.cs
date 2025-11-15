using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniERP.Web.Models;
using Microsoft.AspNetCore.Authorization;

namespace MiniERP.Web.Controllers
{
    
    [Authorize(Roles = "Admin,User")] // Both Admins and Users can access
    public class PurchaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------- INDEX (List POs) -------------------
        public async Task<IActionResult> Index()
        {
            var pos = await _context.PurchaseOrders
                        .Include(p => p.Item)
                        .ToListAsync();

            return View(pos);
        }

        // ------------------- CREATE (GET) -------------------
        public async Task<IActionResult> Create()
        {
            // Load items for dropdown
            ViewBag.Items = await _context.Items.ToListAsync();
            return View();
        }

        // ------------------- CREATE (POST) -------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder model)
        {
            if (!ModelState.IsValid)
            {
                foreach (var error in ModelState)
                {
                    foreach (var err in error.Value.Errors)
                    {
                        Console.WriteLine($"ERROR in {error.Key}: {err.ErrorMessage}");
                    }
                }

                ViewBag.Items = await _context.Items.ToListAsync();
                return View(model);
            }

            var item = await _context.Items.FindAsync(model.ItemId);

            model.TotalPrice = item.UnitPrice * model.Quantity;

            _context.PurchaseOrders.Add(model);

            item.Quantity += model.Quantity;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ------------------- DELETE (POST) -------------------
        public async Task<IActionResult> Delete(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);

            if (po == null)
                return NotFound();

            var item = await _context.Items.FindAsync(po.ItemId);

            // Reverse inventory impact
            item.Quantity -= po.Quantity;

            _context.PurchaseOrders.Remove(po);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
