using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cloud.Models
{
    public class Disk
    {
        public string id { get; set; }
        public string DiskName { get; set; }
        public string ArtistName { get; set; }
        public int ReleaseYear { get; set; }
        public string Language { get; set; }
        public Song[] Songs { get; set; }

        public static List<Disk> ConvertStringIntoListOfDisks(string disksAsStr)
        {
            if (string.IsNullOrEmpty(disksAsStr)) return new List<Disk>();
            return System.Text.Json.JsonSerializer.Deserialize<List<Disk>>(disksAsStr);
        }
    }

    public class Song
    {
        public string SongName { get; set; }
        public double Duration { get; set; }
        public string Composer { get; set; }
        public string Genre { get; set; }
        public string Lyrics { get; set; }
    }
}
