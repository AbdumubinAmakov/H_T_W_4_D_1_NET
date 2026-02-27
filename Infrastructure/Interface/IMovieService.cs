using System;
using Domain;

namespace Infrastructure.Interface;

public interface IMovieService
{
    List<Movies> GetAllMovies();
    Movies GetMovieById(int id);
    void AddMovie(Movies movies);
    void Update(Movies movies);
    void DeleteMovies(int id);
}
