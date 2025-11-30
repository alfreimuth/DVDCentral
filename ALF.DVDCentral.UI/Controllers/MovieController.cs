using ALF.DVDCentral.BL;
using ALF.DVDCentral.BL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualStudio.Web.CodeGeneration.Design;

namespace ALF.DVDCentral.UI.Controllers
{
    public class MovieController : AuthenticateController
    {
        // Use Dependency Injection to get the host.
        private readonly IWebHostEnvironment _host;

        [ActivatorUtilitiesConstructor]
        public MovieController(IWebHostEnvironment host)
        {
            _host = host;
        }
        public MovieController()
        {
        }

        /*private void ProcessImage(MovieVM movieVM)
        {
            try
            {
                if (programVM.File != null)
                {
                    programVM.Program.ImagePath = programVM.File.FileName;

                    string path = _host.WebRootPath + "\\images\\";

                    using (var stream = System.IO.File.Create(path + programVM.File.FileName))
                    {
                        programVM.File.CopyTo(stream);
                        ViewBag.Message = "File Uploaded Successfully...";
                    }
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }*/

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
