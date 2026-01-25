using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniERP.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace MiniERP.Web.Controllers
{
    [Authorize(Roles = "Admin,User")]
    public class PurchaseController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PurchaseController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ------------------- INDEX -------------------
        public async Task<IActionResult> Index()
        {
            var pos = await _context.PurchaseOrders
                .Include(p => p.Item)
                .ToListAsync();

            return View(pos);
        }

        // ------------------- CREATE (GET) -------------------
        public IActionResult Create()
        {
            ViewBag.ItemList = new SelectList(
                _context.Items,
                "ItemId",
                "ItemName"
            );

            return View();
        }

        // ------------------- CREATE (POST) -------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PurchaseOrder model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ItemList = new SelectList(
                    _context.Items,
                    "ItemId",
                    "ItemName"
                );

                return View(model);
            }

            var item = await _context.Items.FindAsync(model.ItemId);
            if (item == null)
            {
                ModelState.AddModelError("ItemId", "Invalid item selected");

                ViewBag.ItemList = new SelectList(
                    _context.Items,
                    "ItemId",
                    "ItemName"
                );

                return View(model);
            }

            model.TotalPrice = item.UnitPrice * model.Quantity;

            _context.PurchaseOrders.Add(model);
            item.Quantity += model.Quantity;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ------------------- DELETE -------------------
        public async Task<IActionResult> Delete(int id)
        {
            var po = await _context.PurchaseOrders.FindAsync(id);
            if (po == null) return NotFound();

            var item = await _context.Items.FindAsync(po.ItemId);
            if (item != null)
                item.Quantity -= po.Quantity;

            _context.PurchaseOrders.Remove(po);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
