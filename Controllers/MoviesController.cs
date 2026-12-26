using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO.Compression;
using System.Linq;
using System.Threading.Tasks;
using System.Reflection;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using MovieDataBase.Models;
using MovieDataBase.Services;

namespace MovieDataBase.Controllers
{
    public class MoviesController : Controller
    {
        private readonly TmdbService _tmdb;
            public MoviesController(TmdbService tmdb) => _tmdb = tmdb;

            public async Task<IActionResult> Index(string? q)
            {
                var movies = string.IsNullOrEmpty(q)
                    ? await _tmdb.GetPopularMoviesAsync()
                    : await _tmdb.SearchMoviesAsync(q);
                return View(movies);
            }

            public async Task<IActionResult> Details(int id)
            {
                var movie = await _tmdb.GetMovieDetailsAsync(id);
                if (movie == null) return NotFound();
                return View(movie);
            }
    }
}
