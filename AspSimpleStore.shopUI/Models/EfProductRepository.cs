namespace AspSimpleStore.shopUI.Models;

    public class EfProductRepository : IProductRepository
    {
        private readonly StoreDbContext storeDbContext;
        public EfProductRepository(StoreDbContext storeDbContext)
        {
            this.storeDbContext = storeDbContext;
        }
        public PageData<Product> GetAll(int pageNumber, int pageSize, string category)
        {
            var result = new PageData<Product>
            {
                PageInfo = new PageInfo
                {
                    PageSize = pageSize,
                    PageNumber = pageNumber,
                }
            };

            result.Data =  storeDbContext.Products.Where(c=>string.IsNullOrWhiteSpace(category) || c.Category.Name == category).Skip((pageNumber - 1) * pageSize).Take(pageSize).ToList();
            result.PageInfo.TotalCount = storeDbContext.Products.Where(c => string.IsNullOrWhiteSpace(category) || c.Category.Name == category).Count();
            return result;
        }

    public Product GetById(int id)
    {
        return storeDbContext.Products.FirstOrDefault(p => p.Id == id);
    }
}
public class EfCategoryRepository:ICategoryRepository
{
    private readonly StoreDbContext storeDbContext;
    public EfCategoryRepository(StoreDbContext storeDbContext)
    {
        this.storeDbContext = storeDbContext;
    }
    public List<string> GetAllCategories() =>
     storeDbContext.Categories.Select(c => c.Name). ToList();
}
