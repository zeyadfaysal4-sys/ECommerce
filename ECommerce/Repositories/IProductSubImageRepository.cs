using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repositories
{
    public interface IProductSubImageRepository : IRepository<ProductSubImage>
    {
        public void RemoveRange(IEnumerable<ProductSubImage> productSubImages);
        
    }
}
