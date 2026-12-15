class Student
{
    public string name;
    public int age;
    public int grade;

    public static string SchoolName = "Bal Pratibha School";
}

class Program
{
    static void Main(string[] args)
    {
        Student s1 = new Student();
        s1.name = "Khushi";
        s1.age = 16;
        s1.grade = 10;
        
        Student s2 = new Student();
        s2.name = "Apshana";
        s2.age = 17;
        s2.grade = 10;
        
        // displaying first student's details
        Console.WriteLine("First Student:");
        Console.WriteLine($"Name: {s1.name}");
        Console.WriteLine($"Age: {s1.age}");
        Console.WriteLine($"Grade: {s1.grade}");
        
        // displaying second student's details
        Console.WriteLine("\nSecond Student:");
        Console.WriteLine($"Name: {s2.name}");
        Console.WriteLine($"Age: {s2.age}");
        Console.WriteLine($"Grade: {s2.grade}");
        
        Console.WriteLine($"\nSchool Name: {Student.SchoolName}");
    }
}