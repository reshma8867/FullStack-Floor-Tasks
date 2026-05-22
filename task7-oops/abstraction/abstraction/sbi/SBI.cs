using sbi;

class SBI : IBank
{
    public void Withdraw()
    {
        Console.WriteLine("Money Withdrawn from SBI");
    }

    public void CheckBalance()
    {
        Console.WriteLine("Balance Checked in SBI");
    }
}