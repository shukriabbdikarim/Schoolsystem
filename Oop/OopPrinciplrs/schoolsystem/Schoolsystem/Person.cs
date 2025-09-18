namespace SchoolSystem
{
    //Abstract basklass for Personer(elever och personal)
    public abstract class Person
    {
        // Namn , personnummer och epost
        public string name { get; set; } = "";
        public string Personnummer { get; set; } = "";
        public string Epost { get; set; } = "";

    }
}

