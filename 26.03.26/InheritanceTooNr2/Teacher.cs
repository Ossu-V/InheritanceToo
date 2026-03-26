namespace InheritanceTooNr2
{
    class Teacher : Person
    {
        public override void Human()
        {
            Console.WriteLine("This is a teacher. HairColor: " + HairColor + ", Age: " + Age);
        }
    }
}
