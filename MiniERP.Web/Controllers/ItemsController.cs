using Microsoft.AspNetCore.Mvc;
using MiniERP.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace MiniERP.Web.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admins can access
    public class ItemsController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Constructor Dependency Injection
        public ItemsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ---------------- INDEX : LIST ALL ITEMS ----------------
        public async Task<IActionResult> Index()
        {
            var items = await _context.Items.ToListAsync();
            return View(items);
        }

        // ---------------- CREATE (GET) ----------------
        public IActionResult Create()
        {
            return View();
        }

        // ---------------- EDIT (GET) ----------------
        public async Task<IActionResult> Edit(int id)
        {
            var item = await _context.Items.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            return View(item);
        }


        // ---------------- CREATE (POST) ----------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Item item)
        {
            if (!ModelState.IsValid)
            {
                return View(item);
            }

            _context.Items.Add(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------------- EDIT (POST) ----------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Item item)
        {
            if (id != item.ItemId)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(item);
            }

            _context.Items.Update(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // ---------------- DELETE ----------------
        public async Task<IActionResult> Delete(int id)
        {
            var item = await _context.Items.FindAsync(id);

            if (item == null)
            {
                return NotFound();
            }

            _context.Items.Remove(item);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}
