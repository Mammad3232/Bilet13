using Bilet13.Areas.AdminPanel.ViewModels;
using Bilet13.DAL;
using Bilet13.Models;
using Microsoft.AspNetCore.Mvc;
using System.Reflection;

namespace Bilet13.Areas.AdminPanel.Controllers
{
    [Area("AdminPanel")]
    public class MemberController : Controller
    {
        private readonly AppDbContext _context;
        public MemberController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View(_context.products.Where(x => !x.IsDeleted).ToList());
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public  async Task<IActionResult> Create(CreateVM vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);  
            }
            Products product = new Products
            {
              
                Title= vm.Title,    
                Name= vm.Name,
                IsDeleted=false
            };
            if (vm.imageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream); 
                }
               product.ImageURL=fileName;
            }
          await _context.products.AddAsync(product);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }
            Products products = _context.products.Where(x => !x.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (products == null)
            {
                return BadRequest();
            }
            products.IsDeleted = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
            }

        public IActionResult Update(int? id)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }
            Products products = _context.products.Where(x => !x.IsDeleted).FirstOrDefault(c => c.Id == id);
            if (products == null)
            {
                return BadRequest();
            }
            UpdateVM productss = new UpdateVM
            {
               Name = products.Name,
               Title=products.Title,
                Id = products.Id,
            };
            return View(productss);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(  UpdateVM vm )
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            Products products = _context.products.Where(x => !x.IsDeleted).FirstOrDefault(c => c.Id ==vm.Id);
            if (products == null)
            {
                return BadRequest();
            }

            products.Title = vm.Title;
            products.Name = vm.Name;
            if (vm.imageFile != null)
            {
                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.imageFile.FileName);
                string filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                using (FileStream stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.imageFile.CopyToAsync(stream);
                }
                products.ImageURL = fileName;
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }

    }
    }
