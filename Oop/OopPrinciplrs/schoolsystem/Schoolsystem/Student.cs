namespace Schoolsystem
{
    // Klassen Student representerar en student med dess inskrivningsdatum, ålder, program och inskrivna kurser
    public class Student  
    {
        // Inskrivningsdatum för studenten, standardvärde är dagens datum
        public DateTime InskrivningsDatum { get; set; } = DateTime.Now;
        // Ålder på studenten
        public int Age { get; set; }
        // Programmet studenten är inskriven i
        public string Program { get; set; } = "";
        // Lista över kurser som studenten är inskriven i
        public List<Inskrivning> EnrolledCourses { get; set; } = new List<Inskrivning>(); 
        


    }
}