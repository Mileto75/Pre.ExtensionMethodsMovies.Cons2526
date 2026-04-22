using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pre.Movies.Cons.Models
{
    public class MovieInfoModel
    {
        public int Id  { get; set; }
        public string Title{ get; set; }
        public string Genres { get; set; }
        public int Year { get; set; }
        public int Oscars{ get; set; }
    }
}
