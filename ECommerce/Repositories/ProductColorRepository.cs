 namespace ECommerce.Repositories
{
    public class ProductColorRepository : Repository<ProductColor>
    {
        public void RemoveRange(IEnumerable<ProductColor> productColors)
        {
            _context.ProductColors.RemoveRange(productColors);
        }
    }
}
