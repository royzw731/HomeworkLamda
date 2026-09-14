using static HomeworkLamda.Student;

namespace HomeworkLamda
{
    public class Program//////
    {
       public static bool IsExcellent(Student student)
        {
            return student.Name == "אבי";
        }
        static void Main(string[] args)
        {

            ClassFilter myFilter = IsExcellent;

            Student s1 = new Student { Name = "אבי", StudentClass = "יב1" }; // סעיף א

            Console.WriteLine(myFilter(s1));
            myFilter = delegate (Student student)
            {
                return student.StudentClass == "יב1";
            };// סעיף ב1

            Console.WriteLine(myFilter(s1));
            myFilter = (Student student) => { return student.StudentClass == "יב1"; };
            Console.WriteLine(myFilter(s1)); // ב2

            myFilter = student => student.StudentClass == "יב1";

            Console.WriteLine(myFilter(s1));   // ב3

            Func<Student, string> getName = student => student.Name.ToUpper();

            Console.WriteLine(getName(s1)); // ג1

            Action<Student> printStudent = student => {Console.WriteLine("Name: " + student.Name); Console.WriteLine("Class: " + student.StudentClass);};
            printStudent(s1); // ג2

            Predicate<Student> longName = student => student.Name.Length > 4;

            Console.WriteLine(longName(s1)); // ג3

            Action<Student> printStudentName = student => Console.WriteLine(student.Name);

            printStudentName += student => Console.WriteLine(student.StudentClass);

            printStudentName(s1); // ד

            List<Student> students = new List<Student>
        {
            new Student { Name = "אבי", StudentClass = "יב1" },
            new Student { Name = "נועה", StudentClass = "יב2" },
            new Student { Name = "ישראל", StudentClass = "יב3" },
            new Student { Name = "דני", StudentClass = "יב2" },
            new Student { Name = "רותם", StudentClass = "יב3" }
        }; // הרשימהה

            int count = students.Count(student => student.StudentClass == "יב2");

            Console.WriteLine(count);

            Student foundStudent = students.Find(student => student.Name == "נועה");

            Console.WriteLine(foundStudent.Name);

            List<Student> filteredStudents = students.Where(student => student.StudentClass == "יב3").ToList();

            foreach (Student student in filteredStudents)
            {
                Console.WriteLine(student.Name);
            }



        }

    }
}
