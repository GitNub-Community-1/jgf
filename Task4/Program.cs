System.Console.Write("Введите свой id ");
int a = Convert.ToInt32(Console.ReadLine());
System.Console.Write("Введите своё имя: ");
string b =  Console.ReadLine();

BankAccount bank = new BankAccount(a, b);
bank.FrozenAccount();
System.Console.Write("Введите сумму которую хотите начислить на баланс:");
int add = Convert.ToInt32(Console.ReadLine());
bank.Deposit(add);
System.Console.Write("Введите сумму которую хотите снять с баланса:");
int take = Convert.ToInt32(Console.ReadLine());
bank.Withdraw(take);