using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Extensions;
using ALF.DVDCentral.UI.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class CustomerController : AuthenticateController
    {
        // GET: CustomerController
        public ActionResult Index()
        {
            ViewBag.Title = "List of Customers";
            return View(CustomerManager.Load());
        }

        // GET: CustomerController/Details/5
        public ActionResult Details(int id)
        {
            ViewBag.Title = "Customer Details";
            return View(CustomerManager.LoadById(id));
        }

        // GET: CustomerController/Create
        public IActionResult Create()
        {
            ViewBag.Title = "Create a Customer";
            if (Authenticate.IsAuthenticated(HttpContext))
                return View();
            else
                return RedirectToAction("Login", "User", new { returnUrl = UriHelper.GetDisplayUrl(HttpContext.Request) });
        }

        // POST: CustomerController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BL.Models.Customer entity, bool rollback = false)
        {
            try
            {
                int userId = HttpContext.Session.GetObject<int>("userID");
                entity.UserId = userId;
                CustomerManager.Insert(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: CustomerController/Edit/5
        public IActionResult Edit(int id)
        {
            ViewBag.Title = "Edit Customer";
            return AuthenticateUser() ?? View(CustomerManager.LoadById(id));
        }

        // POST: CustomerController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Customer entity, bool rollback = false)
        {
            try
            {
                CustomerManager.Update(entity, rollback);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ViewBag.Error = ex.Message;
                return View(entity);
            }
        }

        // GET: CustomerController/Delete/5
        public ActionResult Delete(int id)
        {
            ViewBag.Title = "Delete a Customer";
            return View(CustomerManager.LoadById(id));
        }

        // POST: CustomerController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, Customer entity, bool rollback = false)
        {
            try
            {
                CustomerManager.Delete(id, rollback);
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
