using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class MovieController : Controller
    {
        // GET: MovieController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Movies";
            return View("IndexCard", MovieManager.Load());
        }

        // GET: DeclarationController
        public ActionResult Browse(int id)
        {
            var entity = GenreManager.LoadById(id);
            ViewBag.Title = $"List of {entity.Description} Declarations";
            return View(nameof(Index), MovieManager.Load(null, id));

        }

        // GET: MovieController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Movie Details";
            return View(MovieManager.LoadById(id));
        }

        // GET: MovieController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Movie";
            return View(MovieManager.LoadById(id));
        }

        // POST: MovieController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Movie entity, bool rollback = false)
        {
            try
            {
                MovieManager.Delete(id, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }
    }
}
