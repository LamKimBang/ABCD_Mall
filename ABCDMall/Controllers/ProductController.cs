using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace ABCDMall.Controllers
{
    [Route("product")]
    public class ProductController : Controller
    {
        private ProductService productService;
        //private CategoryService categoryService;
        private IWebHostEnvironment webHostEnvironment;

        public ProductController(ProductService _productService, IWebHostEnvironment _webHostEnvironment)
        {
            productService = _productService;
            //categoryService = _categoryService;
            webHostEnvironment = _webHostEnvironment;
        }
        [Route("index")]
        [Route("")]
        //[Route("~/")]
        public IActionResult Index()
        {
            ViewBag.products = productService.findAll();
            return View();
        }
        //[Route("details/{id}")]
        //public IActionResult Details(int id)
        //{
        //    ViewBag.products = productService.findById(id);
        //    return View("Details");
        //}

        //[Route("searchbyprices")]
        //public IActionResult SearchByPrices(double min, double max)
        //{
        //    ViewBag.products = productService.findByPrices(min, max);
        //    ViewBag.min = min;
        //    ViewBag.max = max;
        //    return View("Index");
        //}
        //[Route("searchbydates")]
        //public IActionResult SearchByDates(string from, string to)
        //{
        //    var datefrom = DateOnly.ParseExact(from, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //    var dateto = DateOnly.ParseExact(to, "dd/MM/yyyy", CultureInfo.InvariantCulture);
        //    ViewBag.products = productService.findByDates(datefrom, dateto);
        //    ViewBag.from = from;
        //    ViewBag.to = to;
        //    return View("Index");
        //}
        //[Route("searchbycategory")]
        //public IActionResult SearchByCategory(int categoryId)
        //{
        //    if (categoryId == -1)
        //    {
        //        ViewBag.products = productService.findAll();
        //    }
        //    else
        //    {
        //        ViewBag.products = productService.findByCategory(categoryId);
        //    }

        //    return View("Index");
        //}
        //[HttpGet]
        //[Route("add")]
        //public IActionResult Add()
        //{
        //    var product = new Product();
        //    product.Created = DateOnly.FromDateTime(DateTime.Now);
        //    ViewBag.categories = categoryService.findAll();
        //    return View("Add", product);
        //}
        [HttpPost]
        [Route("add")]
        public IActionResult Add(Product product, IFormFile file)
        {
            if (file == null)
            {
                product.ProductImage = "images.png";
            }
            else
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "images", fileName);//duong dan ve wwwroot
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
        //[HttpGet]
        //[Route("delete/{id}")]
        //public IActionResult Delete(int id)
        //{
        //    if (productService.Delete(id))
        //    {
        //        TempData["Msg"] = "Success";
        //    }
        //    else
        //    {
        //        TempData["Msg"] = "Failed";
        //    }
        //    return RedirectToAction("Index");
        //}
        //[HttpGet]
        //[Route("edit/{id}")]
        //public IActionResult Edit(int id)
        //{
        //    var product = productService.findById(id);
        //    ViewBag.categories = categoryService.findAll();
        //    return View("Edit", product);
        //}
        //[HttpPost]
        //[Route("edit/{id}")]
        //    public IActionResult Edit(int id, Product product,IFormFile file)
        //    {
        //        if (file != null)
        //        {
        //            var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
        //            var path = Path.Combine(webHostEnvironment.WebRootPath, "images", fileName);//duong dan ve wwwroot
        //            using (var fileStream = new FileStream(path, FileMode.Create))
        //            {
        //                file.CopyTo(fileStream);
        //            }
        //            product.Photo = fileName;
        //        }
        //        if (productService.Update(product))
        //        {
        //            TempData["Msg"] = "Success";
        //            return RedirectToAction("index");
        //        }
        //        else
        //        {
        //            TempData["Msg"] = "Failed";
        //            return RedirectToAction("edit", "product", new {Id = id});
        //        }
        //    }
    }
}
