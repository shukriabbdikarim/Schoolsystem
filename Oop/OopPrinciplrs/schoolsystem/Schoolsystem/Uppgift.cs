using System; 
namespace Schoolsystem
{
    // Uppgift representerar en uppgift som ges i en kurs
    public class Uppgift
    {
        // Unikt ID för uppgiften
        public string Titel { get; set; } = "";
        // Beskrivning av uppgiften
        public string Beskrivning { get; set; } = "";
        // Datum när uppgiften ska lämnas in
        public DateTime Inlamningsdatum { get; set; }
        // Poäng för uppgiften
        public Kurs? Kurs { get; set; }
    }
}