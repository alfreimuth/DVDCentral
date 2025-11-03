using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class GenreController : Controller
    {
        // GET: GenreController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Genres";
            return View(GenreManager.Load());
        }

        // GET: GenreController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Genre Details";
            return View(GenreManager.LoadById(id));
        }

        // GET: GenreController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Add Genre";
            return View(new BL.Models.Genre());
        }

        // POST: GenreController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Genre entity, bool rollback = false)
        {
            try
            {
                GenreManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: GenreController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Genre";
            return View(GenreManager.LoadById(id));
        }

        // POST: GenreController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Genre entity, bool rollback = false)
        {
            try
            {
                GenreManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: GenreController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Genre";
            return View(GenreManager.LoadById(id));
        }

        // POST: GenreController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Genre entity, bool rollback = false)
        {
            try
            {
                GenreManager.Delete(id, rollback);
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
