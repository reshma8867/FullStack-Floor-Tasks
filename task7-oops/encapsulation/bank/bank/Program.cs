class Bank
{
    private int balance;

    public void SetBalance(int amount)
    {
        if(amount >= 0)
        {
            balance = amount;
        }
        else
        {
            Console.WriteLine("Invalid Amount");
        }
    }

    public int GetBalance ()
    {
        return balance;
    }
}


class  Program
{
    static void Main()
    {
        Bank b = new Bank();

        b.SetBalance(5000);

        Console.WriteLine("Balance: " + b.GetBalance());

        b.SetBalance(-200);
    }
}