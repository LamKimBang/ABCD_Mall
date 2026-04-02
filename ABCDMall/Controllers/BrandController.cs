using ABCDMall.Helpers;
using ABCDMall.Models;
using ABCDMall.Services;
using Microsoft.AspNetCore.Mvc;


namespace ABCDMall.Controllers
{
    [Route("brand")]
    public class BrandController : Controller
    {
        private ProductService productService;
        private BrandService brandService;
        private BrandTypeService brandTypeService;
        private FloorService floorService;
        private IWebHostEnvironment webHostEnvironment;

        public BrandController(ProductService _productService, BrandService _brandService, BrandTypeService _brandTypeService, FloorService _floorService, IWebHostEnvironment _webHostEnvironment)
        {
            productService = _productService;
            brandTypeService = _brandTypeService;
            brandService = _brandService;
            floorService = _floorService;
            webHostEnvironment = _webHostEnvironment;
        }

        [Route("index")]
        public IActionResult Index(int? id)
        {
            if (id == null)
            {
                ViewBag.brands = brandService.findAll();
            }
            else
            {
                ViewBag.brands = brandService.findByFloorId(id);
                ViewBag.floorId = id;
            }
            return View();
        }

        [Route("details")]
        public IActionResult Details(int id)
        {
            ViewBag.products = productService.findAll();
            ViewBag.brand = brandService.findById(id);
            return View("Details");
        }

        [Route("filterByBrandType")]
        public IActionResult filterByBrandType(int brandTypeId)
        {
            if (brandTypeId == -1)
            {
                ViewBag.brands = brandService.findAll();
            }
            else
            {
                ViewBag.brands = brandService.findByBrandTypeId(brandTypeId);
            }

            return View("Index");
        }

        [Route("filterByFloor")]
        public IActionResult filterByFloor(int floorId)
        {
            if (floorId == -1)
            {
                ViewBag.brands = brandService.findAll();
            }
            else
            {
                ViewBag.brands = brandService.findByFloorId(floorId);
            }

            return View("Index");
        }

        [Route("filter")]
        public IActionResult FilterBrand(int brandTypeId, int floorId)
        {
            List<BrandDto> brands = new List<BrandDto>();
            var tempBrands = brandService.findAll();

            if (brandTypeId != -1)
            {
                tempBrands = tempBrands.Where(b => b.BrandTypeId == brandTypeId).ToList();
            }

            if (floorId != -1)
            {
                tempBrands = tempBrands.Where(b => b.FloorId == floorId).ToList();
            }

            foreach (var brand in tempBrands)
            {
                var brandDto = new BrandDto
                {
                    BrandId = brand.BrandId,
                    BrandName = brand.BrandName,
                    BrandImage = brand.BrandImage,
                    FloorId = brand.FloorId,
                    BrandDescription = brand.BrandDescription,
                    BrandTypeId = brand.BrandTypeId,
                    BrandImageStore = brand.BrandImageStore
                };
                brands.Add(brandDto);
            }

            //if (brandTypeId == -1 && floorId == -1)
            //{
            //    ViewBag.brands = brandService.findAll();
            //    ViewBag.brandTypeId = brandTypeId;
            //    ViewBag.floorId = floorId;
            //}
            //else if (brandTypeId == -1 && floorId != -1)
            //{
            //    ViewBag.brands = brandService.findByFloorId(floorId);
            //    ViewBag.brandTypeId = brandTypeId;
            //    ViewBag.floorId = floorId;

            //}
            //else if (brandTypeId != -1 && floorId == -1)
            //{
            //    ViewBag.brands = brandService.findByBrandTypeId(brandTypeId);
            //    ViewBag.brandTypeId = brandTypeId;
            //    ViewBag.floorId = floorId;

            //}
            //else
            //{
            //    ViewBag.brands = brandService.filterBrands(brandTypeId, floorId);
            //    ViewBag.brandTypeId = brandTypeId;
            //    ViewBag.floorId = floorId;

            //}

            //ViewBag.brands = tempBrands;
            //ViewBag.brandTypeId = brandTypeId;
            //ViewBag.floorId = floorId;

            return new JsonResult(brands);
        }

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
        [HttpGet]
        [Route("add")]
        public IActionResult Add()
        {
            var brand = new Brand();
            ViewBag.Floors = floorService.findAll();
            return View("Add", brand);
        }
        [HttpPost]
        [Route("add")]
        public IActionResult Add(Brand brand, IFormFile file)
        {
            ViewBag.Floors = floorService.findAll();
            Console.WriteLine(ViewBag.Floors = floorService.findAll());
            if (file == null)
            {
                brand.BrandImage = "images.png";
            }
            else
            {
                var fileName = FileHelpers.genereteFileName(file.FileName);//phat sinh ten file ngau nhien
                var path = Path.Combine(webHostEnvironment.WebRootPath, "images", fileName);//duong dan ve wwwroot
                using (var fileStream = new FileStream(path, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }
                brand.BrandImage = fileName;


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
