using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuizGameApp.Models
{
    public class CountryName
    {
        public string common { get; set; }
        public string official { get; set; }
    }

    public class Country
    {
        public CountryName name { get; set; }
        public List<string> capital { get; set; }
        public Dictionary<string, string> flags { get; set; }
    }
}
