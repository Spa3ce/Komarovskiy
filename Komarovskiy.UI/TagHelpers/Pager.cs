using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.TagHelpers;
using Microsoft.AspNetCore.Razor.TagHelpers;
using Microsoft.AspNetCore.Routing;
using System.Text.Encodings.Web;

namespace Komarovskiy.UI.TagHelpers
{
    public class Pager(LinkGenerator linkGenerator,
        IHttpContextAccessor httpContextAccessor) : TagHelper
    {
        // номер текущей страницы
        [HtmlAttributeName("page-current")]
        public int CurrentPage { get; set; }

        [HtmlAttributeName("page-total")]
        public int TotalPages { get; set; }

        [HtmlAttributeName("current-page")]
        public int? CurrentPageAlias { set { if (value.HasValue) CurrentPage = value.Value; } }

        [HtmlAttributeName("total-pages")]
        public int? TotalPagesAlias { set { if (value.HasValue) TotalPages = value.Value; } }

        // имя категории объектов
        public string? Category { get; set; }

        // имя действия и контроллера (из примера вызова <pager ...>)
        public string Action { get; set; } = "Index";
        public string Controller { get; set; } = "Product";

        // признак страниц администратора
        public bool Admin { get; set; } = false;

        int Prev => CurrentPage == 1 ? 1 : CurrentPage - 1;
        int Next => CurrentPage == TotalPages ? TotalPages : CurrentPage + 1;

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "div";
            output.AddClass("row", HtmlEncoder.Default);

            var nav = new TagBuilder("nav");
            nav.Attributes.Add("aria-label", "pagination");

            var ul = new TagBuilder("ul");
            ul.AddCssClass("pagination");

            #region Кнопка предыдущей страницы
            ul.InnerHtml.AppendHtml(
                CreateListItem(Category, Prev, "<span aria-hidden=\"true\">&laquo;</span>"));
            #endregion

            #region Разметка кнопок переключения страниц
            for (var index = 1; index <= TotalPages; index++)
            {
                ul.InnerHtml.AppendHtml(
                    CreateListItem(Category, index, String.Empty));
            }
            #endregion

            #region Кнопка следующей страницы
            ul.InnerHtml.AppendHtml(
                CreateListItem(Category, Next, "<span aria-hidden=\"true\">&raquo;</span>"));
            #endregion

            nav.InnerHtml.AppendHtml(ul);
            output.Content.AppendHtml(ul);
        }

        TagBuilder CreateListItem(string? category, int pageNo, string? innerText)
        {
            var li = new TagBuilder("li");
            li.AddCssClass("page-item");
            if (pageNo == CurrentPage && String.IsNullOrEmpty(innerText))
                li.AddCssClass("active");

            var a = new TagBuilder("a");
            a.AddCssClass("page-link");

            var routeData = new { pageno = pageNo, category = category };
            string? url;

            if (Admin)
                url = linkGenerator.GetPathByPage(httpContextAccessor.HttpContext, page: "/Index", values: routeData);
            else
                url = linkGenerator.GetPathByAction(Action, Controller, routeData);

            a.Attributes.Add("href", url);

            var text = String.IsNullOrEmpty(innerText)
                ? pageNo.ToString()
                : innerText;

            a.InnerHtml.AppendHtml(text);
            li.InnerHtml.AppendHtml(a);

            return li;
        }
    }
}