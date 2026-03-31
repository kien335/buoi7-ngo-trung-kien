using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using buoi7.Data;
using buoi7.Models;

namespace buoi7.Controllers
{
    public class ProductController : Controller
    {
        private readonly buoi7Context _context;

        public ProductController(buoi7Context context)
        {
            _context = context;
        }

        // GET: Product
        public async Task<IActionResult> Index(string searchString, int? searchCategory, string sortOrder, int pageNumber = 1, int pageSize = 5)
        {
            if (_context.product == null)
            {
                return Problem("Entity set 'buoi7Context.product' is null.");
            }

            // 1. Lưu trạng thái sắp xếp và lọc vào ViewData
            ViewData["CurrentSort"] = sortOrder;
            ViewData["NameSortParm"] = String.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["PriceSortParm"] = sortOrder == "Price" ? "price_desc" : "Price";
            ViewData["CurrentFilter"] = searchString;
            ViewData["CategoryFilter"] = searchCategory;

            // 2. Lấy danh sách Category cho nút Select (Dropdown)
            ViewBag.Categories = new SelectList(_context.category, "CategoryId", "CategoryName", searchCategory);

            var products = from p in _context.product.Include(p => p.Category)
                           select p;

            // 3. Lọc theo tên sản phẩm
            if (!String.IsNullOrEmpty(searchString))
            {
                products = products.Where(p => p.Name != null && p.Name.Contains(searchString));
            }

            // 4. Lọc theo ID danh mục (Nút Select)
            if (searchCategory.HasValue)
            {
                products = products.Where(p => p.CategoryId == searchCategory.Value);
            }

            // 5. Xử lý sắp xếp
            switch (sortOrder)
            {
                case "name_desc":
                    products = products.OrderByDescending(p => p.Name);
                    break;
                case "Price":
                    products = products.OrderBy(p => p.Price);
                    break;
                case "price_desc":
                    products = products.OrderByDescending(p => p.Price);
                    break;
                default:
                    products = products.OrderBy(p => p.Name);
                    break;
            }

            // 6. Phân trang
            var totalItems = await products.CountAsync();
            var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

            var pagedProducts = await products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            var viewModel = new productPageViewModel
            {
                Products = pagedProducts,
                CurrentPage = pageNumber,
                TotalPages = totalPages
            };

            return View(viewModel);
        }

        public IActionResult Create()
        {
            ViewData["CategoryId"] = new SelectList(_context.category, "CategoryId", "CategoryName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Price,CategoryId")] Product product)
        {
            if (ModelState.IsValid)
            {
                _context.Add(product);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["CategoryId"] = new SelectList(_context.category, "CategoryId", "CategoryName", product.CategoryId);
            return View(product);
        }

        // Bạn có thể thêm các hàm Details, Edit, Delete tương tự bên dưới
    }
}