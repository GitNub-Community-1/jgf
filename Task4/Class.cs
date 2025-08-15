public class BankAccount
{
    private int accountid;
    private int balance;
    public string OwnerName;
    private bool isFrozen;
    private int password = 080809;
    public BankAccount(int id, string ownername)
    {
        accountid = id;
        OwnerName = ownername;
    }
    public void FrozenAccount()
    {
        isFrozen = true;
    }
    public void UnFrozenAccount()
    {
        isFrozen = false;
    }
    public void ChangeBalance(int a, int b)
    {
        if (a == password)
        {
            balance = b;
        }
        else
        {
            System.Console.WriteLine("Парлль Непраивльный");
        }
    }
    public void Frozen(int a, bool b)
    {
        if (a == password)
        {
            isFrozen = b;
        }
        else
        {
            System.Console.WriteLine("Парлль Непраивльный");
        }
    }
    public void Deposit(int a)
    {
        if (isFrozen == false && a > 0)
        {
            balance += a;
            System.Console.WriteLine("Счёт успешно пополнин! ");
        }
        if (isFrozen == true && a > 0)
        {
            System.Console.WriteLine("Ваш Счёт заморожен! Подождите Разморозку счета или сообщите нам!");
        }
        if (isFrozen == false && a < 0)
        {
            System.Console.WriteLine("Число для поплнение должно быть положительно");
        }
    }
    public void Withdraw(int a)
    {
        if (isFrozen == false && a > 0)
        {
            balance -= a;
            System.Console.WriteLine("Деньги успешно были сняты!");
        }
        if (isFrozen == true && a <= balance)
        {
            System.Console.WriteLine("Ваш Счёт заморожен! Пожалуйста подождиет когда счёт разморозиться или же сообщите в нашу службу поддержки по номерам +123456789 ");
        }
        if (isFrozen == false && a > balance)
        {
            System.Console.WriteLine(" Ошибка, Недостаточно средст на счету .Число для снятие должно не привишать ваш баланс! ");
        }
        if (isFrozen == true)
        {
            System.Console.WriteLine("Ваш Счёт заморожен! Пожалуйста подождиет когда счёт разморозиться или же сообщите в нашу службу поддержки по номерам +123456789 ");
        }
    }
    
}