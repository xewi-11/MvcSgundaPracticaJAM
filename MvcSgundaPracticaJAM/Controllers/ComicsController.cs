using Microsoft.AspNetCore.Mvc;
using MvcSgundaPracticaJAM.Models;
using MvcSgundaPracticaJAM.Repositories;

namespace MvcSgundaPracticaJAM.Controllers
{
    public class ComicsController : Controller
    {
        private RepositoryComics repo;

        public ComicsController()
        {
            this.repo = new RepositoryComics();
        }
        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();
            return View(comics);
        }

        public IActionResult Details(int idcomic)
        {
            Comic comic = this.repo.GetDetailsComic(idcomic);
            return View(comic);
        }
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Comic comic)
        {
            await this.repo.InsertComicAsync(comic.nombre, comic.imagen, comic.descripcion);
            return RedirectToAction("Index");
        }
    }
}
