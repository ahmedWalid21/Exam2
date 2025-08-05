namespace Exam2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject s = new Subject(1, "OOP");
            s.CreateExam();
            Console.WriteLine($" Starting Exam: {s.SubjectName}");
            s.SubjectExam.ShowExam();

        }
    }
}
