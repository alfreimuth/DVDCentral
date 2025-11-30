using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class DirectorController : AuthenticateController
    {
        // GET: DirectorController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Directors";
            return View(DirectorManager.Load());
        }

        // GET: DirectorController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Director Details";
            return View(DirectorManager.LoadById(id));
        }

        // GET: DirectorController/Create
        public IActionResult Create()
        {
            ViewBag.Title = "Add Director";
            return AuthenticateUser() ?? View(new BL.Models.Director());
        }

        // POST: DirectorController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Director entity, bool rollback = false)
        {
            try
            {
                DirectorManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: DirectorController/Edit/5
        public IActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Director";
            return AuthenticateUser() ?? View(DirectorManager.LoadById(id));
        }

        // POST: DirectorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Director entity, bool rollback = false)
        {
            try
            {
                DirectorManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: DirectorController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Director";
            return View(DirectorManager.LoadById(id));
        }

        // POST: DirectorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Director entity, bool rollback = false)
        {
            try
            {
                DirectorManager.Delete(id, rollback);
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
