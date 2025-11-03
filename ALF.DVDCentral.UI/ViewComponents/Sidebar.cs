using ALF.DVDCentral.BL;
using Microsoft.AspNetCore.Mvc;

namespace ALF.Declaration.UI.ViewComponents
{
    public class Sidebar : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View(GenreManager
                .Load()
                .OrderBy(g => g.Description));
        }
    }
}
