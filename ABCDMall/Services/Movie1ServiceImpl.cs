using ABCDMall.Models;

namespace ABCDMall.Services
{
    public class Movie1ServiceImpl : Movie1Service
    {
        private DatabaseContext db;

        public Movie1ServiceImpl(DatabaseContext _db)
        {
            db = _db;
        }

        public List<Movie> findAll()
        {
            return db.Movies.ToList();
        }

      
       

        //public List<Product> findByDates(DateOnly from, DateOnly to)
        //{
        //    return db.Products.Where(p => p.Created >= from && p.Created <= to).ToList();
        //}
        //public List<Product> findByKeyword(string keyword)
        //{
        //    return db.Products.Where(p => p.Name.Contains(keyword)).ToList();
        //}

        //public List<Product> findByPrices(double min, double max)
        //{
        //    return db.Products.Where(p => p.Price >= min && p.Price <= max).ToList();
        //}

        /*public bool Created(Brand brand)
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
        }*/

        //public bool Delete(int id)
        //{
        //    try
        //    {
        //        db.Products.Remove(db.Products.Find(id));
        //        return db.SaveChanges() > 0;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}

        //public bool Update(Product product)
        //{
        //    try
        //    {
        //        db.Entry(product).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        //        return db.SaveChanges() > 0;
        //    }
        //    catch
        //    {
        //        return false;
        //    }
        //}
    }
}
