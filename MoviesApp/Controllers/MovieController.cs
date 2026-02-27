// TODO: Nguyen Hai Anh Tran
// TODO: 9013769

using Microsoft.AspNetCore.Mvc;
using MoviesApp.Models;
using MoviesApp.Repository;

namespace MoviesApp.Controllers
{
    public class MovieController : Controller
    {
        // TODO: REMOVE this in-memory list completely.
        // TODO: Replace it with a Repository injected through the constructor.
        private readonly IMovieRepository _movieRepo;

        // TODO: After implementing Repository, delete this constructor.
        public MovieController(IMovieRepository movieRepo)
        {
            _movieRepo = movieRepo;
        }

        // TODO: After Repository implementation, this method must call repository.GetById(id)
        // TODO: Validate the id before searching.
        public IActionResult GetById(int id)
        {
            if (id <= 0)
            {
                return BadRequest("Invalid movie ID.");
            }

            Movie Result = _movieRepo.GetById(id);
            return View("GetById", Result);
        }

        // TODO: After Repository implementation, this must call repository.GetAll()
        public IActionResult Index()
        {
            return View("Index", _movieRepo.GetAll());
        }

        // TODO: Students must implement Add, Edit, Delete actions (GET + POST)
        // TODO: All CRUD actions must use the repository.

        // GET: Movie/Create
        public IActionResult Create()
        {
            return View("Create");
        }

        // POST: Movie/Create
        [HttpPost]
        public IActionResult SaveCreate(Movie movie)
        {
            // Validate the model state before adding the movie to the repository.
            if (ModelState.IsValid)
            {
                _movieRepo.Add(movie);
                _movieRepo.SaveChanges();
                return RedirectToAction("Index");
            }

            // If validation fails, return the same view with the movie data to show validation errors.
            return View("Create", movie);
        }

        // GET: Movie/Edit/{id}
        public IActionResult Edit(int id)
        {
            // Validate the id before searching for the movie.
            if (id <= 0)
            {
                return BadRequest("Invalid movie ID.");
            }

            // Get the movie from the repository using the provided id.
            Movie movie = _movieRepo.GetById(id);

            // If the movie is not found, return a NotFound result.
            if (movie == null)
            {
                return NotFound();
            }

            // Return the Edit view with the movie data to populate the form.
            return View("Edit", movie);
        }

        // POST: Movie/Edit
        [HttpPost]
        public IActionResult SaveEdit(Movie movie)
        {
            // Validate the model state before updating the movie in the repository.
            if (ModelState.IsValid)
            {
                _movieRepo.Edit(movie);
                _movieRepo.SaveChanges();
                return RedirectToAction("Index");
            }
            // If validation fails, return the same view with the movie data to show validation errors.
            return View("Edit", movie);
        }

        public IActionResult Delete(int id)
        {
            // Validate the id before searching for the movie.
            if (id <= 0)
            {
                return BadRequest("Invalid movie ID.");
            }
            // Get the movie from the repository using the provided id.
            Movie movie = _movieRepo.GetById(id);
            // If the movie is not found, return a NotFound result.
            if (movie == null)
            {
                return NotFound();
            }
            // Return the Delete view with the movie data to confirm deletion.
            return View("Delete", movie);
        }

        // POST: Movie/Delete
        [HttpPost]
        public IActionResult SaveDelete(int id)
        {

            // Attempt to delete the movie from the repository using the provided id.
            _movieRepo.Delete(id);
            _movieRepo.SaveChanges();

            // After deletion, redirect to the Index action to show the updated list of movies.
            return RedirectToAction("Index");

        }
    }

}
