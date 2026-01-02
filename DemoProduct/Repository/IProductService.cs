using DemoProduct.Models;

namespace DemoProduct.Repository
{
    public interface IProductService
    {
        public IEnumerable<Product> GetProducts();
        public Product PostProduct(Product product);
    }
}
