using Bank;

public class Program
{
    public static void Main(string[] args)
    {
        Account Acc1 =new Account(1,"sakshi",5000000);
        Acc1.display();
        Acc1.Credit(1000000);
        Acc1.display();
        Acc1.Debit(50000);
        Acc1.display();

    }
}
