namespace InheritanceTooNr2
{
    class Student : Person
    {
        
        public override void Human()
        {
            Console.WriteLine("This is a student. HairColor: " + HairColor + ", Age: " + Age);
        }
    }
}
