using sbi;

class Program
{
    static void Main()
    {
        IBank bank = new SBI();

        bank.Withdraw();
        bank.CheckBalance();
    }
}