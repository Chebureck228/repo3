using static System.Console;
namespace class_Definition;

public abstract class BankAccount
{
    public string? Number { get; set; }
    public decimal Balance { get; protected set; }

    public abstract void Withdraw(decimal amount);
    public virtual void Deposit(decimal amount) { }
}

public class DebitAccount : BankAccount 
{   
    public DebitAccount(string number)
    {
        Number = number;
        Balance = 0;
    }

    public override void Withdraw(decimal amount)
    {
        if (Balance - amount < 0)
            throw new NotEnoughMoneyException("Недостаточно средств для снятия со счета! ", Balance - amount);
        else
        {
            Balance -= amount;
            WriteLine($"Со счета сняты средства в размере: {amount}");
        }
    }

    public override void Deposit(decimal amount) 
    {
        Balance += amount;
        WriteLine($"На счет были зачислены средства в размере: {amount}");
    }
}

// public class CreditAccount : BankAccount 
// {
    
// }

public class NotEnoughMoneyException : Exception
{
    public decimal Value;
    public NotEnoughMoneyException(string message, decimal amount)
        : base(message) 
    { 
        Value = amount;
    }
}

public class AccountNotFoundException : Exception
{
    public string Value;
    public AccountNotFoundException(string message, string number)
        : base(message)
    {
        Value = number;
    }
}

public class Client
{
    public string Name { get; set; }
    private List<BankAccount> Accounts { get; set; }

    public Client(string name)
    {
        Name = name;
        Accounts = new();
    }

    public void OpenNewAccount(string name)
    {
        foreach (BankAccount account in Accounts)
        {
            if (account.Number == name)
            {
                WriteLine("У вас уже есть счет с таким номером! ");
                return;
            }
        }
        Accounts.Add(new DebitAccount(name));
    }

    public int FindAccount(string name)
    {
        for (int i = 0; i < Accounts.Count; i++)
        {
            if (Accounts[i].Number == name)
                return i;
        }
        throw new AccountNotFoundException("Счет с таким номером не существует!", name);
    }

    public void Transfer(decimal amount, string outgoing, string ingoing)
    {
        BankAccount from = Accounts[FindAccount(outgoing)];
        BankAccount to = Accounts[FindAccount(ingoing)];
        from.Withdraw(amount);
        to.Deposit(amount);
        WriteLine($"Средства в размере: {amount} были переведены со счета {from.Number} на {to.Number}");
    }

    public void ShowAmount(string acc_number)
    {
        WriteLine($"{this[acc_number].Number}: {this[acc_number].Balance}");
    }

    public BankAccount this[string number]
    {
        get 
        {
            return Accounts[FindAccount(number)];
        }
    }

    public BankAccount this[int index]
    {
        get
        {
            return Accounts[index];
        }
    }
}