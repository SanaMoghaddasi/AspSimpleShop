using System.Globalization;
using AspSimpleStore.Framework.Paginations;

namespace AspSimpleStore.shopUI.Models
{
    public class ProductListViewModel
    {
        public PageData<Product> Data { get; set; }
        public string CurrentCategory { get; set; }
    }
}
