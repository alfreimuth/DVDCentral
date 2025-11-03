using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class FormatController : Controller
    {
        // GET: FormatController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Formats";
            return View(FormatManager.Load());
        }

        // GET: FormatController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Format Details";
            return View(FormatManager.LoadById(id));
        }

        // GET: FormatController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Add Format";
            return View(new BL.Models.Format());
        }

        // POST: FormatController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Format entity, bool rollback = false)
        {
            try
            {
                FormatManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: FormatController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Format";
            return View(FormatManager.LoadById(id));
        }

        // POST: FormatController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Format entity, bool rollback = false)
        {
            try
            {
                FormatManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: FormatController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Format";
            return View(FormatManager.LoadById(id));
        }

        // POST: FormatController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Format entity, bool rollback = false)
        {
            try
            {
                FormatManager.Delete(id, rollback);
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
