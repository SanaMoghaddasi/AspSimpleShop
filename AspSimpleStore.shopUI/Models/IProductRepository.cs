namespace AspSimpleStore.shopUI.Models
{
    public interface IProductRepository
    {
        List<Product> GetAll(int pageNumber, int pageSize);

    }
}
