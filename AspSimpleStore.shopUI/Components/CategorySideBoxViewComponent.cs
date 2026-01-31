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
            var currentCategory = RouteData?.Values["category"];
            ViewBag.Category = currentCategory;
            return View(productRepository.GetAllCategories());
        }
    }
}
