using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class BrandServiceImpl : BrandService
    {
        private DatabaseContext db;

        public BrandServiceImpl(DatabaseContext _db)
        {
            db = _db;
        }

        public List<Brand> findAll()
        {
            return db.Brands.ToList();
        }


        public Brand findById(int id)
        {
            
                return db.Brands.Find(id);      
        }

        public List<Brand> filterBrands(int brandTypeId, int floorId)
        {
            return db.Brands.Where(b => b.BrandTypeId == brandTypeId && b.FloorId == floorId).ToList();
        }

        public List<Brand> findByBrandTypeId(int brandTypeId)
        {

            return db.Brands.Where(b => b.BrandTypeId==brandTypeId).ToList();
        }

        public List<Brand> findByFloorId(int? floorId)
        {
            return db.Brands.Where(b => b.FloorId == floorId).ToList();
        }
        public List<Brand> findByKeyword(string keyword)
        {
            return db.Brands.Where(p => p.BrandName.Contains(keyword)).ToList();
        }

        //public List<Product> findByPrices(double min, double max)
        //{
        //    return db.Products.Where(p => p.Price >= min && p.Price <= max).ToList();
        //}

        public bool Created(Brand brand)
        {
            try
            {
                db.Brands.Add(brand);
                return db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(int id)
        {
            try
            {
                db.Brands.Remove(db.Brands.Find(id));
                return db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Brand brand)
        {
            try
            {
                db.Entry(brand).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
