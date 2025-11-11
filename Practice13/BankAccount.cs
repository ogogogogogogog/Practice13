namespace Practice13;

public abstract class BankAccount
{
    public string AccountNumber { get; set; }
    public decimal Balance { get; protected set; }
    public string Owner { get; set; }

    public BankAccount(string accountNumber, decimal balance, string owner)
    {
        AccountNumber = accountNumber;
        Balance = balance;
        Owner = owner;
    }

    public virtual void Deposit(decimal amount)
    {
        Balance += amount;
        Console.WriteLine($"{Owner}: пополнение {amount}, баланс {Balance}");
    }

    public abstract void Withdraw(decimal amount);
}

public class CheckingAccount : BankAccount
{
    public decimal OverdraftLimit { get; set; }

    public CheckingAccount(string number, decimal balance, string owner, decimal overdraft)
        : base(number, balance, owner)
    {
        OverdraftLimit = overdraft;
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance + OverdraftLimit >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Снятие {amount}, баланс {Balance}");
        }
        else Console.WriteLine("Превышен лимит овердрафта!");
    }
}

public class SavingsAccount : BankAccount
{
    public double InterestRate { get; set; }

    public SavingsAccount(string number, decimal balance, string owner, double rate)
        : base(number, balance, owner)
    {
        InterestRate = rate;
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Снятие {amount}, баланс {Balance}");
        }
        else Console.WriteLine("Недостаточно средств!");
    }
}

public class CreditAccount : BankAccount
{
    public decimal CreditLimit { get; set; }
    public DateTime DueDate { get; set; }

    public CreditAccount(string number, decimal balance, string owner, decimal limit, DateTime dueDate)
        : base(number, balance, owner)
    {
        CreditLimit = limit;
        DueDate = dueDate;
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance + CreditLimit >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Кредитное снятие {amount}, баланс {Balance}");
        }
        else Console.WriteLine("Превышен кредитный лимит!");
    }
}
