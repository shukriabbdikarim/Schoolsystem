using System;

namespace Schoolsystem
{
    // Lärare är en typ av Personal
    public class Larare : Personal
    {
        // Anställningsnummer
        public string Anstallningsnummer { get; set; } = "";
        // Anställningsdatum
        public DateTime Anstallningsdatum { get; set; }
        public string Amne { get; set; } = "";
        // Kurser som läraren undervisar i
        public List<Kurs> UndervisadeKurser { get; set; } = new List<Kurs>(); 
        private List<Uppgift> uppgifter = new List<Uppgift>();
        public void AddUppgift(Uppgift uppgift)
        {
            uppgifter.Add(uppgift);
        }

    }
}