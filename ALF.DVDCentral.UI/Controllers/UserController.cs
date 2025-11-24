using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using ALF.DVDCentral.UI.Extensions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace ALF.DVDCentral.UI.Controllers
{
    public class UserController : Controller
    {

        public IActionResult Seed()
        {
            UserManager.Seed();
            return View();
        }

        public IActionResult Logout()
        {
            HttpContext?.Session.SetObject("user", null);
            HttpContext?.Session.SetObject("fullname", string.Empty);
            return View();
        }

        public IActionResult Login(string returnUrl)
        {
            TempData["returnurl"] = returnUrl;
            ViewBag.Title = "Login";
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(User user)
        {
            try
            {
                bool result = UserManager.Login(user);

                // If I get here, I was able to login

                HttpContext?.Session.SetObject("user", user);
                HttpContext?.Session.SetObject("fullname", user.FullName);

                if (TempData?["returnurl"] != null)
                    return Redirect(TempData["returnurl"]?.ToString()!);

                return RedirectToAction(nameof(Index), "Home");
            }
            catch (Exception ex)
            {
                ViewBag.Title = "Login";
                ViewBag.Error = ex.Message;
                return View(user);
                throw;
            }
        }

        // GET: UserController
        public ActionResult Index()
        {
            return View();
        }

        // GET: UserController/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: UserController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: UserController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UserController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: UserController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: UserController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: UserController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
