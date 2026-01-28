using AspSimpleStore.shopUI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.Routing;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace AspSimpleStore.ShopUI.Infrastructures
{
    [HtmlTargetElement("div", Attributes = "page-model")]

    public class PagerTagHelper : TagHelper
    {
        private readonly IUrlHelperFactory urlHelperFactory;
        public PagerTagHelper(IUrlHelperFactory helperFactory)
        {
            urlHelperFactory = helperFactory;
        }


        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }
        public PageInfo PageModel { get; set; }
        public string PageAction { get; set; }
        public bool PageClassesEnabled { get; set; } = false;
        public string PageClass { get; set; }
        public string PageClassNormal { get; set; }
        public string PageClassSelected { get; set; }
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            IUrlHelper urlHelper = urlHelperFactory.GetUrlHelper(ViewContext);

            output.TagName = "ul";
            output.Attributes.SetAttribute("class", "pagination justify-content-center");

            TagBuilder prevLi = new("li");
            prevLi.AddCssClass("page-item");

            if (PageModel.PageNumber == 1)
                prevLi.AddCssClass("disabled");

            TagBuilder prevLink = new("a");
            prevLink.AddCssClass("page-link");
            prevLink.Attributes["href"] = urlHelper.Action(PageAction, new { pageNumber = PageModel.PageNumber - 1 });
            prevLink.InnerHtml.Append("«");

            prevLi.InnerHtml.AppendHtml(prevLink);
            output.Content.AppendHtml(prevLi);

            for (int i = 1; i <= PageModel.PageCount; i++)
            {
                TagBuilder li = new("li");
                li.AddCssClass("page-item");

                if (i == PageModel.PageNumber)
                    li.AddCssClass("active");

                TagBuilder a = new("a");
                a.AddCssClass("page-link");
                a.Attributes["href"] = urlHelper.Action(PageAction, new { pageNumber = i });
                a.InnerHtml.Append(i.ToString());

                li.InnerHtml.AppendHtml(a);
                output.Content.AppendHtml(li);
            }

            TagBuilder nextLi = new("li");
            nextLi.AddCssClass("page-item");

            if (PageModel.PageNumber == PageModel.PageCount)
                nextLi.AddCssClass("disabled");

            TagBuilder nextLink = new("a");
            nextLink.AddCssClass("page-link");
            nextLink.Attributes["href"] = urlHelper.Action(PageAction, new { pageNumber = PageModel.PageNumber + 1 });
            nextLink.InnerHtml.Append("»");

            nextLi.InnerHtml.AppendHtml(nextLink);
            output.Content.AppendHtml(nextLi);
        }

    }
}
