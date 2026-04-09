
namespace proketi.Modules
{
    internal class Student
    {
        public string name;
        public int rollNumber;
        public string grade;

        public Student(string n, int r, string g)
        {
            name = n;
            rollNumber = r;
            grade = g;
        }

        public void Show()
        {
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Roll Number: " + rollNumber);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("-------------------");
        }

    }
}
