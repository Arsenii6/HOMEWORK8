using AccountTypes;
namespace BankAccounts
{
    class BankAccount
    {
        private static long nextAccountNumber = 100000000;
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;

        // Конструктор по умолчанию
        public BankAccount()
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = 0; 
            accountType = AccountType.Current; 
        }
        // Конструктор для заполнения поля баланс
        public BankAccount(decimal initBalance)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = initBalance;
            accountType = AccountType.Current; 
        }
        // Конструктор для заполнения поля тип банковского счета
        public BankAccount(AccountType accType)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = 0;
            accountType = accType;
        }
        // Конструктор для заполнения баланса и типа банковского счета
        public BankAccount(decimal initBalance, AccountType accType)
        {
            accountNumber = GenerateUniqueAccountNumber();
            balance = initBalance;
            accountType = accType;
        }
        private string GenerateUniqueAccountNumber()
        {
            return nextAccountNumber++.ToString();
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
            balance -= amount;
            Console.WriteLine($"Операция снятия выполнена успешно. Осталось на счёте: {balance}.");
            return true;
        }
        public bool TransferMoney(BankAccount targetAccount, decimal amount)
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
        public void DisplayInfo()
        {
            Console.WriteLine($"Номер счёта: {Number}");
            Console.WriteLine($"Баланс: {Balance}");
            Console.WriteLine($"Тип счёта: {Type}");
        }
    }
}

