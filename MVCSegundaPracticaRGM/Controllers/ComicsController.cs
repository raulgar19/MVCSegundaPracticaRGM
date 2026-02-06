using Microsoft.AspNetCore.Mvc;
using MVCSegundaPracticaRGM.Models;
using MVCSegundaPracticaRGM.Repositories;

namespace MVCSegundaPracticaRGM.Controllers
{
    public class ComicsController : Controller
    {
        private RepositoryComic repo;

        public ComicsController()
        {
            this.repo = new RepositoryComic();
        }

        public IActionResult Index()
        {
            List<Comic> comics = this.repo.GetComics();
            return View(comics);
        }

        public IActionResult Details(int id)
        {
            Comic comic = this.repo.GetComicDetails(id);
            return View(comic);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateAsync(Comic comic)
        {
            await this.repo.CreateComic(comic.Nombre, comic.Descripcion, comic.Imagen);
            return RedirectToAction("Index");
        }
    }
}