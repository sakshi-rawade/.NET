namespace Bank;

public class Account
{
    public int AccountNumber;

    public string Name;

    public decimal Balance;
    
    public Account(int An,string name,decimal balance )
    {
        this.AccountNumber = An;
        this.Name= name;
        this.Balance= balance;
    }
    

    public void Credit(decimal Amount)
{
    Balance+=Amount;
}
   public void Debit(decimal Amount)
   {
    Balance-=Amount;
   }

   public void display()
   {
    Console.WriteLine("Account Number"+ AccountNumber);
    Console.WriteLine("Name"+ Name);
    Console.WriteLine("Balance"+ Balance);
   }



}