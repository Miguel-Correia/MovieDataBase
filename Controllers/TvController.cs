using Microsoft.AspNetCore.Mvc;
using MovieDataBase.Models;
using MovieDataBase.Services;

namespace MovieDataBase.Controllers
{
    public class TvController : Controller
    {
        private readonly TmdbService _tmdb;
        public TvController(TmdbService tmdb) => _tmdb = tmdb;

        public async Task<IActionResult> Index(string? q)
        {
            var series = string.IsNullOrEmpty(q)
                ? await _tmdb.GetPopularTvAsync()
                : await _tmdb.SearchTvAsync(q);
            return View(series);
        }

        public async Task<IActionResult> Details(int id)
        {
            var tv = await _tmdb.GetTvDetailsAsync(id);
            if (tv == null) return NotFound();
            return View(tv);
        }
    }
}
