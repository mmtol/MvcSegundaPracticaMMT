using Microsoft.AspNetCore.Mvc;
using MvcSegundaPracticaMMT.Models;
using MvcSegundaPracticaMMT.Repositories;

namespace MvcSegundaPracticaMMT.Controllers
{
    public class ComicsController : Controller
    {
        RepositoryComics repo;

        public ComicsController()
        {
            repo = new RepositoryComics();
        }

        public IActionResult Index()
        {
            List<Comic> comics = repo.GetComics();
            return View(comics);
        }

        public IActionResult Details(int idcomic)
        {
            Comic comic = repo.FindComic(idcomic);
            return View(comic);
        }
        public IActionResult Insert()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Insert(Comic comic)
        {
            int registros = repo.InsertComic(comic.Nombre, comic.Imagen, comic.Descripcion);
            ViewData["Registros"] = registros;
            return RedirectToAction("Index");
        }
    }
}
