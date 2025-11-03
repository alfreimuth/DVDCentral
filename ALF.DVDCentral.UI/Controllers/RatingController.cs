using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class RatingController : Controller
    {
        // GET: RatingController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Ratings";
            return View(RatingManager.Load());
        }

        // GET: RatingController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Rating Details";
            return View(RatingManager.LoadById(id));
        }

        // GET: RatingController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Add Rating";
            return View(new BL.Models.Rating());
        }

        // POST: RatingController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Rating entity, bool rollback = false)
        {
            try
            {
                RatingManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: RatingController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Rating";
            return View(RatingManager.LoadById(id));
        }

        // POST: RatingController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Rating entity, bool rollback = false)
        {
            try
            {
                RatingManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: RatingController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Rating";
            return View(RatingManager.LoadById(id));
        }

        // POST: RatingController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Rating entity, bool rollback = false)
        {
            try
            {
                RatingManager.Delete(id, rollback);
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
