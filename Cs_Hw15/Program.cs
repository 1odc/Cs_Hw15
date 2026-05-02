using Cs_Hw15;

List<Firm> firms = new List<Firm>
{
    new Firm
    {
        Name = "FoodMaster",
        Founded = DateTime.Now.AddYears(-3),
        Profile = "Marketing",
        Director = "John White",
        EmployeesCount = 150,
        Address = "London",
        Employees = new List<Employee>
        {
            new Employee { FullName="Lionel Messi", Position="Manager", Phone="231234", Email="di@mail.com", Salary=2000 },
            new Employee { FullName="Ivan Petrov", Position="Developer", Phone="451234", Email="ivan@mail.com", Salary=1500 }
        }
    },

    new Firm
    {
        Name = "IT White Group",
        Founded = DateTime.Now.AddDays(-123),
        Profile = "IT",
        Director = "Michael Black",
        EmployeesCount = 250,
        Address = "London",
        Employees = new List<Employee>
        {
            new Employee { FullName="Anna White", Position="Manager", Phone="239999", Email="dianna@mail.com", Salary=3000 }
        }
    }
};
Console.WriteLine("--------Task1----------");

var allFirms = from f in firms select f;
Console.WriteLine("All firms:");
foreach (var f in allFirms)
    Console.WriteLine(f.Name);

var foodFirms = from f in firms where f.Name.Contains("Food") select f;
Console.WriteLine("\nFood firms:");
foreach (var f in foodFirms)
    Console.WriteLine(f.Name);

var marketing = from f in firms where f.Profile == "Marketing" select f;
Console.WriteLine("\nMarketing firms:");
foreach (var f in marketing)
    Console.WriteLine(f.Name);

var marketingOrIT = from f in firms where f.Profile == "Marketing" || f.Profile == "IT" select f;
Console.WriteLine("\nMarketing or IT:");
foreach (var f in marketingOrIT)
    Console.WriteLine(f.Name);

var more100 = from f in firms where f.EmployeesCount > 100 select f;
Console.WriteLine("\nEmployees > 100:");
foreach (var f in more100)
    Console.WriteLine(f.Name);

var range = from f in firms where f.EmployeesCount >= 100 && f.EmployeesCount <= 300 select f;
Console.WriteLine("\nEmployees 100-300:");
foreach (var f in range)
    Console.WriteLine(f.Name);

var london = from f in firms where f.Address == "London" select f;
Console.WriteLine("\nLondon firms:");
foreach (var f in london)
    Console.WriteLine(f.Name);

var directorWhite = from f in firms where f.Director.Contains("White") select f;
Console.WriteLine("\nDirector White:");
foreach (var f in directorWhite)
    Console.WriteLine(f.Name);

var olderThan2Years = from f in firms where f.Founded < DateTime.Now.AddYears(-2) select f;
Console.WriteLine("\nOlder than 2 years:");
foreach (var f in olderThan2Years)
    Console.WriteLine(f.Name);

var last123Days = from f in firms where (DateTime.Now - f.Founded).TotalDays >= 123 select f;
Console.WriteLine("\nFounded >= 123 days ago:");
foreach (var f in last123Days)
    Console.WriteLine(f.Name);

var blackAndWhite = from f in firms where f.Director.Contains("Black") && f.Name.Contains("White") select f;
Console.WriteLine("\nBlack director + White in name:");
foreach (var f in blackAndWhite)
    Console.WriteLine(f.Name);
Console.WriteLine("\n--------Task2----------");

var allFirms2 = firms;
Console.WriteLine("All firms:");
foreach (var f in allFirms2)
    Console.WriteLine(f.Name);

var foodFirms2 = firms.Where(f => f.Name.Contains("Food"));
Console.WriteLine("\nFood firms:");
foreach (var f in foodFirms2)
    Console.WriteLine(f.Name);

var marketing2 = firms.Where(f => f.Profile == "Marketing");
Console.WriteLine("\nMarketing firms:");
foreach (var f in marketing2)
    Console.WriteLine(f.Name);

var marketingOrIT2 = firms.Where(f => f.Profile == "Marketing" || f.Profile == "IT");
Console.WriteLine("\nMarketing or IT:");
foreach (var f in marketingOrIT2)
    Console.WriteLine(f.Name);

var more100_2 = firms.Where(f => f.EmployeesCount > 100);
Console.WriteLine("\nEmployees > 100:");
foreach (var f in more100_2)
    Console.WriteLine(f.Name);

var range2 = firms.Where(f => f.EmployeesCount >= 100 && f.EmployeesCount <= 300);
Console.WriteLine("\nEmployees 100-300:");
foreach (var f in range2)
    Console.WriteLine(f.Name);

var london2 = firms.Where(f => f.Address == "London");
Console.WriteLine("\nLondon firms:");
foreach (var f in london2)
    Console.WriteLine(f.Name);

var directorWhite2 = firms.Where(f => f.Director.Contains("White"));
Console.WriteLine("\nDirector White:");
foreach (var f in directorWhite2)
    Console.WriteLine(f.Name);

var olderThan2Years2 = firms.Where(f => f.Founded < DateTime.Now.AddYears(-2));
Console.WriteLine("\nOlder than 2 years:");
foreach (var f in olderThan2Years2)
    Console.WriteLine(f.Name);

var last123Days2 = firms.Where(f => (DateTime.Now - f.Founded).TotalDays >= 123);
Console.WriteLine("\nFounded >= 123 days ago:");
foreach (var f in last123Days2)
    Console.WriteLine(f.Name);

var blackAndWhite2 = firms.Where(f => f.Director.Contains("Black") && f.Name.Contains("White"));
Console.WriteLine("\nBlack director + White in name:");
foreach (var f in blackAndWhite2)
    Console.WriteLine(f.Name);

Console.WriteLine("\n--------Task3----------");

var employees = firms.SelectMany(f => f.Employees);
Console.WriteLine("All employees:");
foreach (var e in employees)
    Console.WriteLine(e.FullName);

var salaryFilter = firms.SelectMany(f => f.Employees).Where(e => e.Salary > 2000);
Console.WriteLine("\nSalary > 2000:");
foreach (var e in salaryFilter)
    Console.WriteLine(e.FullName);

var managers = firms.SelectMany(f => f.Employees).Where(e => e.Position == "Manager");
Console.WriteLine("\nManagers:");
foreach (var e in managers)
    Console.WriteLine(e.FullName);

var phone23 = firms.SelectMany(f => f.Employees).Where(e => e.Phone.StartsWith("23"));
Console.WriteLine("\nPhone starts with 23:");
foreach (var e in phone23)
    Console.WriteLine(e.FullName);

var emailDi = firms.SelectMany(f => f.Employees).Where(e => e.Email.StartsWith("di"));
Console.WriteLine("\nEmail starts with di:");
foreach (var e in emailDi)
    Console.WriteLine(e.FullName);

var lionel = firms.SelectMany(f => f.Employees).Where(e => e.FullName.Contains("Lionel"));
Console.WriteLine("\nName contains Lionel:");
foreach (var e in lionel)
    Console.WriteLine(e.FullName);