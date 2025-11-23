using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class OrderItemController : Controller
    {
        // GET: OrderItemController
        public ActionResult Index()
        {
            ViewBag.Title = "List of OrderItems";
            return View(OrderItemManager.Load());
        }

        // GET: OrderItemController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "OrderItem Details";
            return View(OrderItemManager.LoadById(id));
        }

        // GET: OrderItemController/Create
        public ActionResult Create()
        {
            ViewBag.Title = "Add OrderItem";
            return View(new BL.Models.OrderItem());
        }

        // POST: OrderItemController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.OrderItem entity, bool rollback = false)
        {
            try
            {
                OrderItemManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: OrderItemController/Edit/5
        public ActionResult Edit(int id)
        {
            ViewBag.Title = "Edit OrderItem";
            return View(OrderItemManager.LoadById(id));
        }

        // POST: OrderItemController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, OrderItem entity, bool rollback = false)
        {
            try
            {
                OrderItemManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: OrderItemController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a OrderItem";
            return View(OrderItemManager.LoadById(id));
        }

        // POST: OrderItemController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, OrderItem entity, bool rollback = false)
        {
            try
            {
                OrderItemManager.Delete(id, rollback);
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
