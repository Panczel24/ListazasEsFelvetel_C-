using System;
using System.Collections.Generic;
using System.Text;

namespace ListazasEsFelvetel
{
    internal class Statisztika
    {
        private static List<Movie> movies = new List<Movie>();
        public static void Run()
        {
            try
            {
                movies = Database.GetMovies();
            }
            catch (Exception ex)
            {
                Console.WriteLine("nem sikerült kapcsolódni az adatbázishoz");
                Console.WriteLine(ex.Message);
                Environment.Exit(1);
            }

            AtlagosErtekeles();
            LegmagasabbErtekelesuFilm();
            FilmekSzama2000Utan();
            KeresesMufajAlapjan();
            //Console.WriteLine(movies.Count);
        }

        private static void AtlagosErtekeles()
        {
            double atlag = movies.Average(m => m.Rating) ;
            Console.WriteLine("filmek átlagos ertekelese: "+atlag);
        }


        private static void LegmagasabbErtekelesuFilm()
        {
            Movie film = movies.OrderByDescending(m=>m.Rating).First();
            Console.WriteLine($"Legjobb értékelésű film: {film.Title} - {film.Genre} - {film.Rating}");

        }

        private static void FilmekSzama2000Utan()
        {
            int db = movies.Count(m => m.Year > 2000);
            Console.WriteLine("2000 után lévő filmek száma: " + db);
        }

        public static void KeresesMufajAlapjan()
        {
            Console.WriteLine("add meg a keresett műfajt: ");
            string mufaj = Console.ReadLine();

            var találatok = movies.Where(m => m.Genre == mufaj).OrderByDescending(m => m.Year).ToList();

            if (találatok.Count == 0)
            {
                Console.WriteLine("nincs ilyen film");
            }
            else
            {
                foreach (var f in találatok)
                {

                Console.WriteLine($"{f.Title}-{f.Genre} - {f.Year} - {f.Rating}");
                }
            }
        }


            
    }
}
