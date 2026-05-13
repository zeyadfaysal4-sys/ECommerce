namespace ECommerce.ViewModels
{
    public class RelatedWithproductVM
    {
        public Product Product { get; set; }

        public IEnumerable<Product> RelatedProducts { get; set; }

    }
}
