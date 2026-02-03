using AspSimpleStore.shopUI.Models;

namespace AspSimpleStore.Infra.Data.Sql.Categories;

public class EfCategoryRepository : ICategoryRepository
{
    private readonly StoreDbContext storeDbContext;
    public EfCategoryRepository(StoreDbContext storeDbContext)
    {
        this.storeDbContext = storeDbContext;
    }
    public List<string> GetAllCategories() =>
     storeDbContext.Categories.Select(c => c.Name).ToList();
}
