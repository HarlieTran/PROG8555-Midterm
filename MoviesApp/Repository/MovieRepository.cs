using MoviesApp.Data;
using MoviesApp.Models;

namespace MoviesApp.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private readonly MovieAppDbContext _context;

        public MovieRepository(MovieAppDbContext context)
        {
            _context = context;
        }
        public void Add(Movie movie)
        {
            _context.Movies.Add(movie);
        }

        public void Delete(int id)
        {
            _context.Movies.Remove(_context.Movies.Find(id));
        }

        public void Edit(Movie movie)
        {
            _context.Movies.Update(movie);
        }

        public List<Movie> GetAll()
        {
            return _context.Movies.ToList();
        }

        public Movie GetById(int id)
        {
            return _context.Movies.FirstOrDefault(m => m.Id == id);
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
