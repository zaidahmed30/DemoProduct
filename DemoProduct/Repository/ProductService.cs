using DemoProduct.Data;
using DemoProduct.Models;

namespace DemoProduct.Repository
{
    public class ProductService : IProductService
    {
        ProductContext _context;
        public ProductService(ProductContext context)
        {
            _context = context;
        }
        public IEnumerable<Product> GetProducts()
        {
            return _context.Products.ToList();
        }

        public Product PostProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChangesAsync();
            return product;
        }
    }
}
