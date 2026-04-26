namespace ECommerce.Repositories
{
    public class ProductSubImageRepository : Repository<ProductSubImage>
    {
        public void RemoveRange(IEnumerable<ProductSubImage> productSubImages)
        {
            _context.ProductSubImages.RemoveRange(productSubImages);
        }
    }
}
