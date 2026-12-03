using System;
using System.Collections.Generic;
using System.Linq;

class Employee
{
    public string FullName { get; set; }
    public string Position { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public double Salary { get; set; }

    public Employee(string fullName, string position,
        string phone, string email, double salary)
    {
        FullName = fullName;
        Position = position;
        Phone = phone;
        Email = email;
        Salary = salary;
    }

    public override string ToString()
    {
        return $"{FullName} | {Position} | {Phone} | {Email} | Salary: {Salary}";
    }
}

class Firm
{
    public string Name { get; set; }
    public DateTime FoundationDate { get; set; }
    public string BusinessProfile { get; set; }
    public string Director { get; set; }
    public int EmployeesCount { get; set; }
    public string Address { get; set; }

    public List<Employee> Employees { get; set; }

    public Firm(string name, DateTime foundationDate,
        string businessProfile, string director,
        int employeesCount, string address)
    {
        Name = name;
        FoundationDate = foundationDate;
        BusinessProfile = businessProfile;
        Director = director;
        EmployeesCount = employeesCount;
        Address = address;

        Employees = new List<Employee>();
    }

    public override string ToString()
    {
        return $"{Name} | Founded: {FoundationDate:dd.MM.yyyy} | " +
               $"{BusinessProfile} | Director: {Director} | " +
               $"Employees: {EmployeesCount} | Address: {Address}";
    }
}

class Program
{
    static int SumDigits(int number)
    {
        number = Math.Abs(number);
        int sum = 0;

        while (number > 0)
        {
            sum += number % 10;
            number /= 10;
        }

        return sum;
    }

    static void Main()
    {
        // Creating an array of firms
        Firm[] firms =
        {
            new Firm("Food Market", new DateTime(2018, 5, 10),
                "Marketing", "John White", 150, "London"),

            new Firm("IT Solutions", new DateTime(2020, 3, 15),
                "IT", "Lionel Black", 250, "New York"),

            new Firm("White Food Company", new DateTime(2022, 6, 1),
                "Marketing", "David Black", 80, "London"),

            new Firm("Tech World", new DateTime(2024, 1, 20),
                "IT", "Michael White", 120, "Paris"),

            new Firm("Business Group", new DateTime(2023, 11, 10),
                "Finance", "Robert Brown", 300, "London")
        };

        // Adding employees
        firms[0].Employees.Add(new Employee(
            "Lionel Messi", "Manager", "231234567",
            "lionel@mail.com", 2500));

        firms[0].Employees.Add(new Employee(
            "David Smith", "Developer", "441234567",
            "david@mail.com", 3000));

        firms[1].Employees.Add(new Employee(
            "Lionel White", "Manager", "239876543",
            "diana@mail.com", 4000));

        firms[1].Employees.Add(new Employee(
            "John Brown", "Designer", "551234567",
            "john@mail.com", 2800));

        firms[2].Employees.Add(new Employee(
            "Michael Black", "Manager", "231112233",
            "mike@mail.com", 3500));

        firms[2].Employees.Add(new Employee(
            "Lionel Green", "Accountant", "771234567",
            "diana.green@mail.com", 2200));

        firms[3].Employees.Add(new Employee(
            "Robert White", "Developer", "231234111",
            "robert@mail.com", 3200));

        firms[4].Employees.Add(new Employee(
            "Lionel Brown", "Manager", "991234567",
            "lionel.brown@mail.com", 5000));


        // Task 1
        Console.WriteLine("\nAll firms:");

        var result1 = from f in firms
                      select f;

        foreach (var f in result1)
            Console.WriteLine(f);

        Console.WriteLine("\nFirms containing Food:");

        var result2 = from f in firms
                      where f.Name.Contains("Food")
                      select f;

        foreach (var f in result2)
            Console.WriteLine(f);
        Console.WriteLine("\nMarketing firms:");

        var result3 = from f in firms
                      where f.BusinessProfile == "Marketing"
                      select f;

        foreach (var f in result3)
            Console.WriteLine(f);

        Console.WriteLine("\nMarketing or IT firms:");

        var result4 = from f in firms
                      where f.BusinessProfile == "Marketing" ||
                            f.BusinessProfile == "IT"
                      select f;

        foreach (var f in result4)
            Console.WriteLine(f);

        Console.WriteLine("\nFirms with more than 100 employees:");

        var result5 = from f in firms
                      where f.EmployeesCount > 100
                      select f;

        foreach (var f in result5)
            Console.WriteLine(f);

        Console.WriteLine("\nFirms with 100-300 employees:");

        var result6 = from f in firms
                      where f.EmployeesCount >= 100 &&
                            f.EmployeesCount <= 300
                      select f;

        foreach (var f in result6)
            Console.WriteLine(f);

        Console.WriteLine("\nFirms in London:");

        var result7 = from f in firms
                      where f.Address.Contains("London")
                      select f;

        foreach (var f in result7)
            Console.WriteLine(f);

        Console.WriteLine("\nDirectors with surname White:");

        var result8 = from f in firms
                      where f.Director.Split(' ').Last() == "White"
                      select f;

        foreach (var f in result8)
            Console.WriteLine(f);

        Console.WriteLine("\nFounded more than two years ago:");

        var result9 = from f in firms
                      where f.FoundationDate < DateTime.Now.AddYears(-2)
                      select f;

        foreach (var f in result9)
            Console.WriteLine(f);

        Console.WriteLine("\nFounded exactly 123 days ago:");

        var result10 = from f in firms
                       where f.FoundationDate.Date ==
                             DateTime.Today.AddDays(-123)
                       select f;

        foreach (var f in result10)
            Console.WriteLine(f);

        Console.WriteLine("\nDirectors  with surname Black and company name contains White:");

        var result11 = from f in firms
                       where f.Director.Split(' ').Last() == "Black" &&
                             f.Name.Contains("White")
                       select f;

        foreach (var f in result11)
            Console.WriteLine(f);


        //Task 2
        var method1 = firms.Select(f => f);

        var method2 = firms.Where(f => f.Name.Contains("Food"));

        var method3 = firms.Where(f => f.BusinessProfile == "Marketing");

        var method4 = firms.Where(f =>
            f.BusinessProfile == "Marketing" ||
            f.BusinessProfile == "IT");

        var method5 = firms.Where(f => f.EmployeesCount > 100);

        var method6 = firms.Where(f =>
            f.EmployeesCount >= 100 &&
            f.EmployeesCount <= 300);

        var method7 = firms.Where(f => f.Address.Contains("London"));

        var method8 = firms.Where(f =>
            f.Director.Split(' ').Last() == "White");

        var method9 = firms.Where(f =>
            f.FoundationDate < DateTime.Now.AddYears(-2));

        var method10 = firms.Where(f =>
            f.FoundationDate.Date == DateTime.Today.AddDays(-123));

        var method11 = firms.Where(f =>
            f.Director.Split(' ').Last() == "Black" &&
            f.Name.Contains("White"));

        Console.WriteLine("\nFood companies:");
        foreach (var f in method2)
            Console.WriteLine(f);


        // Task 3
        Console.WriteLine("\nEmployees of Food Market:");

        var employees1 = firms
            .Where(f => f.Name == "Food Market")
            .SelectMany(f => f.Employees);

        foreach (var e in employees1)
            Console.WriteLine(e);

        double salary = 3000;

        Console.WriteLine($"\nEmployees with salary more than {salary}:");

        var employees2 = firms
            .Where(f => f.Name == "IT Solutions")
            .SelectMany(f => f.Employees)
            .Where(e => e.Salary > salary);

        foreach (var e in employees2)
            Console.WriteLine(e);

        Console.WriteLine("\nAll managers:");

        var employees3 = firms
            .SelectMany(f => f.Employees)
            .Where(e => e.Position == "Manager");

        foreach (var e in employees3)
            Console.WriteLine(e);

        Console.WriteLine("\nPhones starting with 23:");

        var employees4 = firms
            .SelectMany(f => f.Employees)
            .Where(e => e.Phone.StartsWith("23"));

        foreach (var e in employees4)
            Console.WriteLine(e);

        Console.WriteLine("\nEmails starting with di:");

        var employees5 = firms
            .SelectMany(f => f.Employees)
            .Where(e => e.Email.StartsWith("di",
                StringComparison.OrdinalIgnoreCase));

        foreach (var e in employees5)
            Console.WriteLine(e);

        Console.WriteLine("\nEmployees named Lionel:");

        var employees6 = firms
            .SelectMany(f => f.Employees)
            .Where(e => e.FullName.Split(' ')[0] == "Lionel");

        foreach (var e in employees6)
            Console.WriteLine(e);


        // Task 4
        int[] numbers = { 121, 75, 81, 99, 123, 456, 10, 5 };

        Console.WriteLine("\nOriginal array:");

        foreach (int n in numbers)
            Console.Write(n + " ");

        var ascending = numbers
            .OrderBy(n => SumDigits(n));

        Console.WriteLine("\n\nAscending:");

        foreach (int n in ascending)
            Console.Write(n + " ");

        var descending = numbers
            .OrderByDescending(n => SumDigits(n));

        Console.WriteLine("\n\nDescending:");

        foreach (int n in descending)
            Console.Write(n + " ");

        Console.WriteLine();
    }
}
