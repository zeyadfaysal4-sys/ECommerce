using Microsoft.EntityFrameworkCore;

namespace ECommerce.Repositories
{
    public interface IProductColorRepository : IRepository<ProductColor>
    {
        public void RemoveRange(IEnumerable<ProductColor> productColors);
       
    }
}
