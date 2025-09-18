using System; 
namespace Schoolsystem
{
    // koppling mellan uppgift och student
    public class Inlamning
    {
        //uppgiften som lämnas in
        public Uppgift? Uppgift { get; set; }
        //studenten som lämnar in uppgiften
        public Student? Student { get; set; }
        //datum för inlämning
        public DateTime Inlamningsdatum { get; set; }
        //filnamn för inlämnad fil
        public string Filnamn { get; set; } = "";
        //filväg för inlämnad fil
        public string Filvag { get; set; } = "";
    }
}