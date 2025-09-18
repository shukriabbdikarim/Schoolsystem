using System;

namespace Schoolsystem
{

    // koppling mellan student och kurs
    public class Inskrivning
    {
        // navigations egenskaper
        public Student? Student { get; set; }
        public  Kurs? Kurs { get; set; }     // kurs som studenten är inskriven i
        public DateTime Inskrivningsdatum { get; set; }
    }

}

