using ABCDMall.Models;

namespace ABCDMall.Services
{
    public interface ProductService
    {
        public List<Product> findAll();
        public Product findById(int id);
        public List<Product> findByBrandId(int brandId);

        public List<Product> findByKeyword(string keyword);
        //public List<Product> findByPrices(double min, double max);

        //public List<Product> findByCategory(int categoryId);
        //public List<Product> findByDates(DateOnly from, DateOnly to);

        public bool Created(Product product);
        public bool Delete(int id);
        public bool Update(Product product);
    }
}
