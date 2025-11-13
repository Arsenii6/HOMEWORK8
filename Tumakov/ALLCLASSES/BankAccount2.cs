using System.Collections;
using AccountTypes;
using BankTransactions;
namespace BankAccounts2
{
    class BankAccount2
    {
        private static long nextAccountNumber = 100000000;
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;
        // Очередь для хранения транзакций
        private Queue transactions = new Queue();
        public BankAccount2()
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = 0;
            accountType = AccountType.Current;
            AddTransaction(0, "Создание счета");
        }

        public BankAccount2(decimal initBalance)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = initBalance;
            accountType = AccountType.Current;
            AddTransaction(initBalance, "Создание счета с начальным балансом");
        }
        public BankAccount2(AccountType accType)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = 0;
            accountType = accType;
            AddTransaction(0, "Создание счета");
        }
        public BankAccount2(decimal initBalance, AccountType accType)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = initBalance;
            accountType = accType;
            AddTransaction(initBalance, "Создание счета с начальным балансом");
        }
        private string GenerateUniqueAccountNumber()
        {
            return nextAccountNumber++.ToString();
        }

        // Метод для добавления транзакции в очередь
        private void AddTransaction(decimal amount, string description = "")
        {
            BankTransaction transaction = new BankTransaction(amount);
            transactions.Enqueue(transaction);

            if (!string.IsNullOrEmpty(description))
            {
                Console.WriteLine($"{description}");
            }
        }

        public string Number
        {
            get { return accountNumber; }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                    throw new Exception("Баланс не может быть отрицательным.");
                decimal difference = value - balance;
                if (difference != 0)
                {
                    AddTransaction(difference);
                }

                balance = value;
            }
        }

        public AccountType Type
        {
            get { return accountType; }
            set { accountType = value; }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма пополнения должна быть положительной.");
                return;
            }
            AddTransaction(amount);
            balance += amount;
            Console.WriteLine($"Операция пополнения выполнена успешно. Новый баланс: {balance}.");
        }

        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > balance)
            {
                Console.WriteLine("Ошибка: Недостаточно средств или неверная сумма.");
                return false;
            }
            AddTransaction(-amount);
            balance -= amount;
            Console.WriteLine($"Операция снятия выполнена успешно. Осталось на счёте: {balance}.");
            return true;
        }
        public bool TransferMoney(BankAccount2 targetAccount, decimal amount)
        {
            Console.WriteLine($"\nПопытка перевода {amount} со счёта {this.Number} на счёт {targetAccount.Number}");
            if (amount <= 0)
            {
                Console.WriteLine("Ошибка: Сумма перевода должна быть положительной.");
                return false;
            }
            bool withdrawalSuccess = this.Withdraw(amount);
            if (withdrawalSuccess)
            {
                targetAccount.Deposit(amount);
                Console.WriteLine($"Перевод выполнен успешно!");
                return true;
            }
            else
            {
                Console.WriteLine("Перевод не выполнен: недостаточно средств на исходном счете.");
                return false;
            }
        }
        // Метод для отображения истории транзакций
        public void DisplayTransactionHistory()
        {
            Console.WriteLine($"\n---История транзакций счёта {Number}---");

            if (transactions.Count == 0)
            {
                Console.WriteLine("Транзакций нет.");
                return;
            }

            int transactionNumber = 1;
            foreach (BankTransaction transaction in transactions)
            {
                Console.Write($"{transactionNumber}. ");
                transaction.DisplayInfo();
                transactionNumber++;
            }
            Console.WriteLine($"Всего транзакций: {transactions.Count}");
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Номер счёта: {Number}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Тип счёта: {Type}");
            Console.WriteLine($"Количество транзакций: {transactions.Count}");
        }
    }
}
