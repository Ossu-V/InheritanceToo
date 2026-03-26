namespace InheritanceTooNr2
{
    internal class Program
    {
        static void Main()
        {
            Console.WriteLine("Isikute klassihierarhia");

            Person p1 = new Student();
            p1.HairColor = "Green";
            p1.Age = 16;
            p1.Human();

            Person p2 = new Teacher();
            p2.HairColor = "Blue";
            p2.Age = 40;
            p2.Human();
        }
    }
}
