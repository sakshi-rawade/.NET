using Emp;





public class Program
{
    public static void Main(string[] args )
    {
        Employee employee = new Employee(
            101,"Sakshee","Rawade","sr@gmail.com",
            50000,5000,1000,22
        );

 employee.DisplayEmployeeDetails();
 
      decimal grossSalary= employee.ComputeBasicPay();
        Console.WriteLine("Gross Salary: "+grossSalary);



      decimal pay=employee.ComputePay();
 Console.WriteLine("Compute Pay: "+pay);


      string fullname=employee.GetFullName();
      Console.WriteLine("fullname: "+fullname);

     
    }
}
