namespace Emp;



public class Employee
{
    public int EmployeeId; 
    public string FirstName;
    public string LastName;
    public string Email;
    public decimal BasicSalary;
    public decimal HRA;
    public decimal DailyWages;
    public int WorkingDays;


     public Employee(
        int employeeId,string firstName, string lastName,
        string email,decimal basicSalary,decimal hra,
        decimal dailyWages,int workingDays)
        {
            EmployeeId=employeeId;
            FirstName=firstName;
            LastName=lastName;
            Email=email;
            BasicSalary=basicSalary;
            HRA=hra;
            DailyWages=dailyWages;
            WorkingDays=workingDays;
        }


    public decimal ComputeBasicPay()
    {
           decimal GrossPay=BasicSalary + HRA;
           return GrossPay;

    }

    public decimal ComputePay()
{
       decimal pay = BasicSalary +HRA;
       return pay;
}

     public string GetFullName()
        {
                return  FirstName + "  " +LastName;
        }

    
     



      public void DisplayEmployeeDetails()
    {
            Console.WriteLine("Employee ID -"+ EmployeeId);
            Console.WriteLine("Name -"+FirstName + LastName);
            Console.WriteLine("Email- "+ Email);
            Console.WriteLine("Daily Wages-"+ DailyWages);
            Console.WriteLine("Working Days -"+WorkingDays);
            Console.WriteLine("Basic Salary -"+BasicSalary);
            Console.WriteLine("HRA-"+HRA);
          
    }
}