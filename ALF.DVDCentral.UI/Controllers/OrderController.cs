using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class OrderController : AuthenticateController
    {
        // GET: OrderController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Orders";
            return View(OrderManager.Load());
        }

        // GET: OrderController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Order Details";
            return View(OrderManager.LoadById(id));
        }

        // GET: OrderController/Create
        public IActionResult Create()
        {
            ViewBag.Title = "Add Order";
            OrderVM orderVM = new OrderVM();
            return AuthenticateUser() ?? View(orderVM);
        }

        // POST: OrderController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Order entity, bool rollback = false)
        {
            try
            {
                OrderManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: OrderController/Edit/5
        public IActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Order";
            OrderVM orderVM = new OrderVM(id);
            return AuthenticateUser() ?? View(orderVM);
        }

        // POST: OrderController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, OrderVM entity, bool rollback = false)
        {
            try
            {
                OrderManager.Update(entity.Order, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: OrderController/Delete/5
        public IActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Order";
            return AuthenticateUser() ?? View(OrderManager.LoadById(id));
        }

        // POST: OrderController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Order entity, bool rollback = false)
        {
            try
            {
                OrderManager.Delete(id, rollback);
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
