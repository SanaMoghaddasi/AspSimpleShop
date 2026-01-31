using AspSimpleStore.shopUI.Models;
using Microsoft.AspNetCore.Mvc;

namespace AspSimpleStore.shopUI.Components
{
    public class CategorySideBoxViewComponent:ViewComponent
    {
        private readonly IProductRepository productRepository;
        public CategorySideBoxViewComponent(IProductRepository productRepository)
        {
            this.productRepository = productRepository;
        }
        public IViewComponentResult Invoke()
        {
            return View(productRepository.GetAllCategories());
        }
    }
}
