using MvcSolidDemo.Models;

namespace MvcSolidDemo.Services
{
    public interface IProductService
    {
        List<Product> GetAllProducts();
    }
}
