using AccountTypes;
using BankAccounts;
using BankAccounts2;
using BankAccounts3;
using Songs;
namespace Tumakov
{
    class Program
    {
        static void Main(string[] args)
        {
            //Задание 1
            Console.WriteLine("№1");
            Console.WriteLine("Демонстрация работы всех конструкторов:");

            BankAccount account11 = new BankAccount();
            Console.WriteLine("\nСоздан через конструктор по умолчанию:");
            account11.DisplayInfo();

            BankAccount account21 = new BankAccount(5000);
            Console.WriteLine("\nСоздан через конструктор с балансом:");
            account21.DisplayInfo();

            BankAccount account31 = new BankAccount(AccountType.Saving);
            Console.WriteLine("\nСоздан через конструктор с типом счета:");
            account31.DisplayInfo();

            BankAccount account41 = new BankAccount(15000, AccountType.Saving);
            Console.WriteLine("\nСоздан через конструктор с балансом и типом:");
            account41.DisplayInfo();

            Console.WriteLine("\nДемонстрация перевода");
            account21.TransferMoney(account31, 1000);

            Console.WriteLine("\nФинальное состояние счетов:");
            account21.DisplayInfo();
            account31.DisplayInfo();

            //Задание 2
            Console.WriteLine("№2");
            Console.WriteLine("Демонстрация работы системы транзакций:");
            BankAccount2 account1 = new BankAccount2();
            Console.WriteLine("\n1. Создан через конструктор по умолчанию:");
            account1.DisplayInfo();
            BankAccount2 account2 = new BankAccount2(5000);
            Console.WriteLine("\n2. Создан через конструктор с балансом:");
            account2.DisplayInfo();
            BankAccount2 account3 = new BankAccount2(AccountType.Saving);
            Console.WriteLine("\n3. Создан через конструктор с типом счета:");
            account3.DisplayInfo();
            BankAccount2 account4 = new BankAccount2(15000, AccountType.Saving);
            Console.WriteLine("\n4. Создан через конструктор с балансом и типом:");
            account4.DisplayInfo();
            Console.WriteLine("\n---Демонстрация операций---");
            account1.Deposit(2000);
            account2.Withdraw(1500);
            account2.TransferMoney(account3, 1000);
            account4.Deposit(2500);
            Console.WriteLine("\nФинальное состояние счетов:");
            account1.DisplayInfo();
            account2.DisplayInfo();
            account3.DisplayInfo();
            account4.DisplayInfo();
            account1.DisplayTransactionHistory();
            account2.DisplayTransactionHistory();
            account3.DisplayTransactionHistory();
            account4.DisplayTransactionHistory();

            //Задание 3
            Console.WriteLine("№3");
            using (BankAccount3 account = new BankAccount3(1000, AccountType.Current))
            {
                account.DisplayInfo();
                account.Deposit(500);
                account.Withdraw(200);
                account.Deposit(300);
                account.DisplayInfo();
            }

            //Задание 4
            Console.WriteLine("№4");
            Song mySong = new Song();
            mySong.PrintInfo();
            Song song1 = new Song("Bohemian Rhapsody", "Queen");
            song1.PrintInfo();
            Song song2 = new Song("Yesterday", "The Beatles", song1);
            song2.PrintInfo();
        }
    }
}