namespace Schoolsystem
{
    //Administatören hanterar administration på skolan
    public class Administrator : Personal
    {
        // Anställningsnummer
        public string Anstallningsnummer { get; set; } = "";
        
        //public DateTime Anstallningsdatum { get; set; }
        public string Ansvarsomrade { get; set; } = "";
    }
}