

namespace class_0313_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe, mary, tom;

            joe = new Test();
            mary = new Test();
            tom = new Test();



            joe.SetGrade(70, 80);
            mary.SetGrade(70, 90);



            Console.WriteLine(joe.GetAvg());
        }
    }
}