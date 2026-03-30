using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TP._2._1.Models;

namespace TP._2._1.Controllers
{
    public class GamesController : Controller
    {
        private static List<Game> _games = new List<Game>
        {
            new Game
            {
                Id = 1,
                Title = "The Witcher 3",
                Genre = "RPG",
                Price = 1499,
                Copies = 100,
                ReleaseDate = new DateTime(2015, 5, 19)
            },
            new Game
            {
                Id = 2,
                Title = "Cyberpunk 2077",
                Genre = "RPG",
                Price = 2499,
                Copies = 200,
                ReleaseDate = new DateTime(2020, 12, 10)
            },
            new Game
            {
                Id = 3,
                Title = "Starfield",
                Genre = "Sci-Fi RPG",
                Price = 3499,
                Copies = 150,
                ReleaseDate = new DateTime(2023, 9, 6)
            }
        };

        // GET: Games
        public IActionResult Index()
        {
            return View(_games);
        }

        // GET: Games/Details/5
        public IActionResult Details(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null)
            {
                return NotFound();
            }
            return View(game);
        }

        // GET: Games/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Games/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Game game)
        {
            if (ModelState.IsValid)
            {
                game.Id = _games.Max(g => g.Id) + 1;
                _games.Add(game);
                return RedirectToAction(nameof(Index));
            }
            return View(game);
        }

        // GET: Games/Edit/5
        public IActionResult Edit(int id)
        {
            var game = _games.FirstOrDefault(g => g.Id == id);
            if (game == null)
            {
                return NotFound();
            }
            return View(game);
        }

        // POST: Games/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Game game)
        {
            if (id != game.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var existingGame = _games.FirstOrDefault(g => g.Id == id);
                if (existingGame != null)
                {
                    existingGame.Title = game.Title;
                    existingGame.Genre = game.Genre;
                    existingGame.Price = game.Price;
                    existingGame.Copies = game.Copies;
                    existingGame.ReleaseDate = game.ReleaseDate;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(game);
        }
    }
}