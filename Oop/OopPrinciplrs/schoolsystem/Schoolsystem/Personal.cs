namespace Schoolsystem
{
    //Abstract klass för all personal på skolan (lärare, administratörer)
    public abstract class Personal 
    {
        // Position, avdelning, anställningsnummer, namn
        public string Position { get; set; } = "";
        // Avdelning
        public string Department { get; set; } = "";
        // Anställningsnummer
        public string PersonalID { get; set; } = "";
        // Namn
        public string Larare { get; set; } = "";


    }
}