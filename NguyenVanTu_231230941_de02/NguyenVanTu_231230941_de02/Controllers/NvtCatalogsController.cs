using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NguyenVanTu_231230941_de02.Models;

namespace NguyenVanTu_231230941_de02.Controllers
{
    public class NvtCatalogsController : Controller
    {
        private readonly nvtappDbContex _context;

        public NvtCatalogsController(nvtappDbContex context)
        {
            _context = context;
        }

        // GET: NvtCatalogs/nvtIndex
        public async Task<IActionResult> nvtIndex()
        {
            return View("nvtIndex", await _context.NvtCatalogs.ToListAsync());
        }

        // GET: NvtCatalogs/nvtDetails/5
        public async Task<IActionResult> nvtDetails(int? id)
        {
            if (id == null) return NotFound();

            var nvtCatalog = await _context.NvtCatalogs
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (nvtCatalog == null) return NotFound();

            return View("nvtDetails", nvtCatalog);
        }

        // GET: NvtCatalogs/nvtCreate
        public IActionResult nvtCreate()
        {
            return View("nvtCreate");
        }

        // POST: NvtCatalogs/nvtCreate
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nvtCreate([Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] NvtCatalog nvtCatalog)
        {
            if (ModelState.IsValid)
            {
                _context.Add(nvtCatalog);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(nvtIndex));
            }
            return View("nvtCreate", nvtCatalog);
        }

        // GET: NvtCatalogs/nvtEdit/5
        public async Task<IActionResult> nvtEdit(int? id)
        {
            if (id == null) return NotFound();

            var nvtCatalog = await _context.NvtCatalogs.FindAsync(id);
            if (nvtCatalog == null) return NotFound();

            return View("nvtEdit", nvtCatalog);
        }

        // POST: NvtCatalogs/nvtEdit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nvtEdit(int id, [Bind("hvtId,hvtCateName,hvtCatePrice,hvtCateQty,hvtPicture,hvtCateActive")] NvtCatalog nvtCatalog)
        {
            if (id != nvtCatalog.hvtId) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(nvtCatalog);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!NvtCatalogExists(nvtCatalog.hvtId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(nvtIndex));
            }
            return View("nvtEdit", nvtCatalog);
        }

        // GET: NvtCatalogs/nvtDelete/5
        public async Task<IActionResult> nvtDelete(int? id)
        {
            if (id == null) return NotFound();

            var nvtCatalog = await _context.NvtCatalogs
                .FirstOrDefaultAsync(m => m.hvtId == id);
            if (nvtCatalog == null) return NotFound();

            return View("nvtDelete", nvtCatalog);
        }

        // POST: NvtCatalogs/nvtDelete/5
        // POST: NvtCatalogs/nvtDelete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> nvtDelete(int id)
        {
            var nvtCatalog = await _context.NvtCatalogs.FindAsync(id);
            if (nvtCatalog != null)
            {
                _context.NvtCatalogs.Remove(nvtCatalog);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(nvtIndex));
        }


        private bool NvtCatalogExists(int id)
        {
            return _context.NvtCatalogs.Any(e => e.hvtId == id);
        }
    }
}
