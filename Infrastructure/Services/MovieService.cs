using System;
using System.Data.Common;
using Dapper;
using Domain;
using Infrastructure.Interface;
using Npgsql;


namespace Infrastructure.Services;

public class MovieService : IMovieService
{
    private const string connectionString = @"Host=localhost;
                                            Port=5432;
                                            Username=postgres;
                                            Database=E-Comerce;
                                            Password=12345";
    public void AddMovie(Movies movies)
    {
        using var connection= new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd=@"inset into movies(title, director, year, duraction)
                values (@title, @director, @year, @duraction)";

        connection.Execute(cmd, movies);

    }

    public void DeleteMovies(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @$"delete  from movies where id = @id";

        connection.Execute(cmd, new{id});

        
    }

    public List<Movies> GetAllMovies()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = @$"select * from movies";
        var courses=connection.Query<Movies>(cmd).ToList();
        return courses;
    }

    public Movies GetMovieById(int id)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var cmd = "select * from movies where id=@id";

        var courses=connection.QuerySingle<Movies>(cmd, new{id});
        return courses;
    }

    public void Update(Movies movies)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var cmd = @"UPDATE movies
                SET title = @title,
                    director=@director,
                    year=@year,
                    duraction=@duraction
                WHERE id = @id";

        connection.Execute(cmd, movies);
    }
}
