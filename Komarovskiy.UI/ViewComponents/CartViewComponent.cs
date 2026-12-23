using Komarovskiy.Domain.Models;
using Microsoft.AspNetCore.Mvc;

namespace Komarovskiy.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            return View(cart);
        }
    }
}
