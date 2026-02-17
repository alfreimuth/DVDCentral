using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ALF.Declaration.UI.ViewComponents
{
    public class ShoppingCartComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            if (HttpContext.Session.GetObject<ShoppingCart>("cart") != null)
            {
                return View(HttpContext.Session.GetObject<ShoppingCart>("cart"));
            }
            else
            {
                return View(new ShoppingCart());
            }
        }
    }
}
