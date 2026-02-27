using MoviesApp.Models;

namespace MoviesApp.Repository
{
    public interface IMovieRepository
    {
            Movie GetById(int id);
            List<Movie> GetAll();
            void Add(Movie movie);
            void Edit(Movie movie);
            void Delete(int id);
            void SaveChanges();
    }
}
