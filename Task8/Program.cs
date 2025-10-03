using System;


using Task8;

        BankAccount acc1 = new BankAccount(1001, 500m, AccountType.Savings);
        BankAccount acc2 = new BankAccount(2001, 1000m, AccountType.Checking);

        acc1.DisplayInfo();
        acc2.DisplayInfo();
        Console.WriteLine("Попытка снять 200 со счёта Savings:");
        acc1.Withdraw(200);
        Console.WriteLine("Попытка снять 1337 со счёта Checking:");
        acc2.Withdraw(1500);
        Console.WriteLine("Итоговое состояние счетов:");
        acc1.DisplayInfo();
        acc2.DisplayInfo();
    
