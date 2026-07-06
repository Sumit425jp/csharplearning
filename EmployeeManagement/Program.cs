using EmployeeManagement;

List<Employee> employees = new List<Employee>();


string choice = "Y";


static void DisplayMenu()
{
    Console.WriteLine("1. Add Employee");
    Console.WriteLine("2. View Employees");
    Console.WriteLine("3. Search Employee by Id");
    Console.WriteLine("4. Exit");
    Console.WriteLine("Enter your choice (1-4):");
    
};
static void addemployee(List<Employee> employees)
{
    Console.WriteLine("Enter the Employee Id:");
    int Id = Convert.ToInt32(Console.ReadLine());

    Employee? foundEmployee = employees.FirstOrDefault(e => e.Id == Id);
    if(foundEmployee != null)
    {
        Console.WriteLine("Employee with this Id already exists. Please enter a unique Id.");
        return;
    };
    Console.WriteLine("Enter the Employee Name:");
    string Name = Console.ReadLine() ?? "";

    Console.WriteLine("Enter the Employee Department:");
    string Department = Console.ReadLine() ?? "";

    Console.WriteLine("Enter the Employee Salary:");
    decimal Salary = Convert.ToDecimal(Console.ReadLine());

    Employee newEmployee = new Employee
    {
        Id = Id,
        Name = Name,
        Department = Department,
        Salary = Salary
};
employees.Add(newEmployee);
Console.WriteLine("Employee added successfully.");
};

static void DisplayEmployees(List<Employee> employees)
{
    Console.WriteLine("\n===== Employee List =====");

    foreach(Employee employee in employees)
    {
        Console.WriteLine("------------------");
        Console.WriteLine($"Id : {employee.Id}");
        Console.WriteLine($"Name : {employee.Name}");
        Console.WriteLine($"Department : {employee.Department}");
        Console.WriteLine($"Salary : {employee.Salary}");
    }
}
while(choice.ToUpper() == "Y")
{
    DisplayMenu();
    string userChoice = Console.ReadLine() ?? "";
    switch(userChoice)
    {
        case "1":
            addemployee(employees);
            break;
        case "2":
            Console.WriteLine("List of Employees:");
            if (employees.Count == 0)
            {
                Console.WriteLine("No employees found.");
            }
            else
            {
                DisplayEmployees(employees);
            }
            break;
        case "3":
            Console.WriteLine("Enter the Employee Id to search:");
            int searchId = Convert.ToInt32(Console.ReadLine());
            Employee? searchedEmployee = employees.FirstOrDefault(e => e.Id == searchId);
            if (searchedEmployee != null)
            {
                Console.WriteLine("----------------------");
                Console.WriteLine($"Id: {searchedEmployee.Id}");
                Console.WriteLine($"Name: {searchedEmployee.Name}");
                Console.WriteLine($"Department: {searchedEmployee.Department}");
                Console.WriteLine($"Salary: {searchedEmployee.Salary}");
            }
            else
            {
                Console.WriteLine("Employee not found.");
            }
            break;
            case "4":
            Console.WriteLine("Exiting the program.");
            return;
        default:
            Console.WriteLine("Invalid choice. Please try again.");
            break;
    }
    Console.WriteLine("Do you want to continue? (Y/N):");
    choice = Console.ReadLine() ?? "";
};
