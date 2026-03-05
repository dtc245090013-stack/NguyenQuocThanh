using Microsoft.AspNetCore.Mvc;
using NguyenQuocThanh.Models;
namespace NguyenQuocThanh.Controllers
{
    public class ProductController : Controller
    {
        //Giả lập dữ liệu sản phẩm
        private static List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Sản phẩm 1", Price = 100 , Description = "1" },
            new Product { Id = 2, Name = "Sản phẩm 2", Price = 200 , Description = "2" },
            new Product { Id = 3, Name = "Sản phẩm 3", Price = 300 , Description = "3"}
        };
        public IActionResult Index()
        {
            return View(products);
        }
        // GET: Product/Details/5
        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        // GET: Product/Create
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(Product newproduct)
        {
                products.Add(newproduct);
                return RedirectToAction(nameof(Index));
        }
        public IActionResult Edit(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
        [HttpPost]
        public IActionResult Edit(Product updatedProduct)
        {
            var product = products.FirstOrDefault(p => p.Id == updatedProduct.Id);
            if (product == null)
            {
                return NotFound();
            }
            product.Name = updatedProduct.Name;
            product.Price = updatedProduct.Price;
            product.Description = updatedProduct.Description;
            return RedirectToAction(nameof(Index));
        }
         public IActionResult Delete(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            return View(product);
        }
    }
}
