namespace InheritanceTooNr2
{
    class Person
    {
        public string HairColor;
        public int Age;

        public virtual void Human()
        {
            Console.WriteLine("This is a person");
        }
    }
}
