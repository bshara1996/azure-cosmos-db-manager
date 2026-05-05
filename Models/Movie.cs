using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cloud.Models
{
    public class Movie
    {
        public string id { get; set; }

        public string Name { get; set; }

        public double Len { get; set; }

        public string Type { get; set; }

        public Actor[] Actors { get; set; }

        public static List<Movie> ConvertStringIntoListOfStudents(string moviesAsStr)
        {
            if (string.IsNullOrEmpty(moviesAsStr)) return new List<Movie>();
            return System.Text.Json.JsonSerializer.Deserialize<List<Movie>>(moviesAsStr);
        }
    }
}
