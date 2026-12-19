using System;
class  NoMoneyException : Exception
{
    public  NoMoneyException(string message) : base(message)
    {
        
    }
}
class Account
{
    private double balance;
    public Account(double balance)
    {
        this.balance = balance;

    }
    public double Balance
    {
        get { return balance; }
    }
    public void Withdraw(double amount)
    {
        if (amount > balance)
        {
            throw new NoMoneyException("not enough money. balance: " + balance + ", requestd: " + amount + ", ያለኝ ብር አላውቅም ነው :");

        }
        balance = balance - amount;
    }
}
class program
{
    static void Main()
    {
        Account acc = new Account(1000);
        try
        {
            Console.Write("amount to withdraw: ");
            double amount = double.Parse(Console.ReadLine());

            acc.Withdraw(amount);
            Console.WriteLine("Done. new balnce: " + acc.Balance);
        }
        catch (NoMoneyException ex)
        {
            Console.WriteLine("error: " + ex.Message);
        }
        catch (FormatException)
        {
            Console.WriteLine("aerror: please eneter a number. ");
        }
    }
}