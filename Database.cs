using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace ListazasEsFelvetel
{
    internal class Database
    {
        private const string ConnectionString = "Server=localhost; Database=moviedb; Uid=root;Pwd=; ";
        public static List<Movie> GetMovies()
        {
            var movies = new List<Movie>();
            using( var conn = new MySqlConnection(ConnectionString))
            {
                conn.Open();
                string query = "SELECT * FROM movies";
                using(var cmd = new MySqlCommand(query, conn))
                {
                   using(var reader = cmd.ExecuteReader())
                   {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string title = reader.GetString("title");
                            string genre = reader.GetString("genre");
                            int year = reader.GetInt32("year");
                            double rating = reader.GetDouble("rating");
                            movies.Add(new Movie(id, title, genre, year, rating));
                        }
                   }
                }
                return movies;
            }
        }
    }
}





