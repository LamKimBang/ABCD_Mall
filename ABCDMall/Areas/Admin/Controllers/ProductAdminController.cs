using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "1")]
    [Area("admin")]
    [Route("admin/product")]
    public class ProductAdminController : Controller
    {
        private BrandService brandService;
        private ProductService productService;
        private IWebHostEnvironment webHostEnvironment;


        public ProductAdminController(BrandService _brandService, ProductService _productService, IWebHostEnvironment _webHostEnvironment)
        {

            brandService = _brandService;
            productService = _productService;
            webHostEnvironment = _webHostEnvironment;
        }
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.Products = productService.findAll();
            return View();
        }
        [HttpGet]
        [Route("add")]
        public IActionResult Add()//HttpGet load danh muc
        {
            var product = new Product();

            ViewBag.brands = brandService.findAll();

            return View("Add", product);
        }

        [Route("add")]
        public IActionResult Add(Product product, IFormFile file, IFormFile file2)
        {
            ViewBag.Brands = brandService.findAll();

            if (file == null)
            {
                product.ProductImage = "images.png";
            }
            else
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/products", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                product.ProductImage = fileName;


            }
            if (productService.Created(product))
            {
                TempData["Msg"] = "Success";
                return RedirectToAction("index");
            }
            else
            {
                TempData["Msg"] = "Failed";
                return RedirectToAction("add");
            }
        }

        [HttpGet]
        [Route("delete")]
        public IActionResult Delete(int id)
        {
            if (productService.Delete(id))
            {
                TempData["Msg"] = "Success";
            }
            else
            {
                TempData["Msg"] = "Failed";
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        [Route("edit")]
        public IActionResult Edit(int id)
        {
            ViewBag.brands = brandService.findAll();
            var product = productService.findById(id);
            return View("Edit", product);
        }
        [HttpPost]
        [Route("edit")]
        public IActionResult Edit(int id, Product product, IFormFile file)
        {
            if (file != null)
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/products", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                product.ProductImage = fileName;
            }
            if (productService.Update(product))
            {
                TempData["Msg"] = "Success";
                return RedirectToAction("index");
            }
            else
            {
                TempData["Msg"] = "Failed";
                return RedirectToAction("edit", "product", new { Id = id });
            }
        }

        [Route("Searchbykeyword")]
        public IActionResult SearchByKeyword(string keyword)
        {
            ViewBag.products = productService.findByKeyword(keyword);
            ViewBag.keyword = keyword;
            return View("Index");
        }

        [Route("details")]
        public IActionResult Details(int id)
        {
            ViewBag.products = productService.findAll();
            ViewBag.brand = brandService.findById(id);
            return View("Details");
        }
    }
}
