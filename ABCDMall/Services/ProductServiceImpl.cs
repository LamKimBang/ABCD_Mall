using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class ProductServiceImpl : ProductService
    {
        private DatabaseContext db;

        public ProductServiceImpl(DatabaseContext _db)
        {
            db = _db;
        }
        public List<Product> findAll()
        {
            return db.Products.ToList();
        }


        public List<Product> findByBrandId(int brandId)
        {
            return db.Products.Where(p => p.BrandId == brandId).ToList();
        }

        //public List<Product> findByDates(DateOnly from, DateOnly to)
        //{
        //    return db.Products.Where(p => p.Created >= from && p.Created <= to).ToList();
        //}
        public List<Product> findByKeyword(string keyword)
        {
            return db.Products.Where(p => p.ProductName.Contains(keyword)).ToList();
        }

        //public List<Product> findByPrices(double min, double max)
        //{
        //    return db.Products.Where(p => p.Price >= min && p.Price <= max).ToList();
        //}

        public bool Created(Product product)
        {
            try
            {
                db.Products.Add(product);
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
                db.Products.Remove(db.Products.Find(id));
                return db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public bool Update(Product product)
        {
            try
            {
                db.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                return db.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }

        public Product findById(int id)
        {
            return db.Products.Find(id);
        }
    }
}
