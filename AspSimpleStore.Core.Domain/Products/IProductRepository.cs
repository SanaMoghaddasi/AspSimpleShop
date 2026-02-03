using AspSimpleStore.Framework.Paginations;

namespace AspSimpleStore.shopUI.Models;

public interface IProductRepository
    {
        PageData<Product> GetAll(int pageNumber, int pageSize, string category);
        Product GetById(int id);
        
    }