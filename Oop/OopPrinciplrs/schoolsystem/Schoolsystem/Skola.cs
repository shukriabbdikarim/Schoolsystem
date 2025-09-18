using System.Collections.Generic;

namespace SchoolSystem
{
    // Skola innehåller en lista av personer (elever och lärare) och kurser
    public class Skola
    {
        // Namn på skolan
        public string SchoolName { get; set; } = "";
        // Adress på skolan
        public string Address { get; set; } = "";
        // Lista av personer (elever och lärare)
        public List<Person> People { get; set; }
        // Lista av kurser
        public string Courses { get; set; }
        // Konstruktor
        public Skola()
        {
            People = new List<Person>();
            Courses = "";
        }
    }




}
