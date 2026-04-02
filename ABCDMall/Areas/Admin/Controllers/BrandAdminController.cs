using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ABCDMall.Areas.Admin.Controllers
{
    [Authorize(AuthenticationSchemes = "AdminScheme", Roles = "1")]
    [Area("admin")]
    [Route("admin/brand")]
    //[Route("~/")]
    public class BrandAdminController : Controller
    {
        private BrandService brandService;
        private FloorService floorService;
        private IWebHostEnvironment webHostEnvironment;
        private BrandTypeService brandTypeService;
        private ProductService productService;

        public BrandAdminController(BrandTypeService _brandTypeService, BrandService _brandService, FloorService _floorService, IWebHostEnvironment _webHostEnvironment, ProductService _productService)
        {
            brandTypeService = _brandTypeService;
            brandService = _brandService;
            floorService = _floorService;
            webHostEnvironment = _webHostEnvironment;
            productService = _productService;
        }
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            ViewBag.brands = brandService.findAll();
            return View();
        }
        [HttpGet]
        [Route("add")]
        public IActionResult Add()//HttpGet load danh muc
        {
            var brand = new Brand();
            //var brandType = new BrandType();
            ViewBag.BrandTypes = brandTypeService.findAll();
            ViewBag.Floors = floorService.findAll();
            return View("Add", brand);
        }

        [Route("add")]
        public IActionResult Add(Brand brand, IFormFile file, IFormFile file2)
        {
            ViewBag.Floors = floorService.findAll();
            Console.WriteLine(ViewBag.Floors = floorService.findAll());
            if (file == null && file2 == null)
            {
                brand.BrandImage = "images.png";
            }
            else
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/brands", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                brand.BrandImage = fileName;

                var fileNameStore = FileHelpers.genereteFileName(file2.FileName);//phat sinh ten file ngau nhien
                var path2 = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/stores", fileNameStore);//duong dan ve wwwroot
                using (var fileStream2 = new FileStream(path2, FileMode.Create))
                {
                    file2.CopyTo(fileStream2);
                }
                brand.BrandImageStore = fileNameStore;

            }
            if (brandService.Created(brand))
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
            if (brandService.Delete(id))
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
            ViewBag.Floors = floorService.findAll();
            var brand = brandService.findById(id);
            ViewBag.BrandTypes = brandTypeService.findAll();
            return View("Edit", brand);
        }
        [HttpPost]
        [Route("edit")]
        public IActionResult Edit(int id, Brand brand, IFormFile file, IFormFile file2)
        {
            if (file != null && file2 != null)
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/brands", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                brand.BrandImage = fileName;

                var fileNameStore = FileHelpers.genereteFileName(file2.FileName);//phat sinh ten file ngau nhien
                var path2 = Path.Combine(webHostEnvironment.WebRootPath, "assets/images/stores", fileNameStore);//duong dan ve wwwroot
                using (var fileStream2 = new FileStream(path2, FileMode.Create))
                {
                    file2.CopyTo(fileStream2);
                }
                brand.BrandImageStore = fileNameStore;
            }
            if (brandService.Update(brand))
            {
                TempData["Msg"] = "Success";
                return RedirectToAction("index");
            }
            else
            {
                TempData["Msg"] = "Failed";
                return RedirectToAction("edit", "brand", new { Id = id });
            }
        }

        [Route("Searchbykeyword")]
        public IActionResult SearchByKeyword(string keyword)
        {
            ViewBag.brands = brandService.findByKeyword(keyword);
            ViewBag.keyword = keyword;
            return View("Index");
        }

        /*[Route("details")]
        public IActionResult Details(int id)
        {
            //ViewBag.products = brandService.findByBrandId(id);
            ViewBag.brands = brandService.findById(id);
            return View("Details");
        }*/

        [Route("details")]
        public IActionResult Details(int id)
        {
            ViewBag.products = productService.findAll();
            ViewBag.brand = brandService.findById(id);
            return View("Details");
        }
        [Route("logout")]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminScheme");
            return RedirectToAction("login", "authentication");
        }
    }
}
