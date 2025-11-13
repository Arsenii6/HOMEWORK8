using AccountTypes;
using BankTransactions;
using System.Collections;
namespace BankAccounts3
{
    class BankAccount3 : IDisposable
    {
        private static long nextAccountNumber = 100000000;
        private string accountNumber;
        private decimal balance;
        private AccountType accountType;
        private Queue transactions = new Queue();
        private bool disposed = false;
        public BankAccount3(decimal initBalance, AccountType accType)
        {
            accountNumber = (nextAccountNumber++).ToString();
            balance = initBalance;
            accountType = accType;
            AddTransaction(initBalance);
        }
        private void AddTransaction(decimal amount)
        {
            BankTransaction transaction = new BankTransaction(amount);
            transactions.Enqueue(transaction);
        }
        public void Dispose()
        {
            if (!disposed)
            {
                WriteTransactionsToFile();
                transactions.Clear();
                GC.SuppressFinalize(this);
                disposed = true;
            }
        }
        private void WriteTransactionsToFile()
        {
            string fileName = $"transactions_{accountNumber}.txt";
            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine($"История транзакций счёта: {accountNumber}");
                writer.WriteLine($"Тип счёта: {accountType}");
                writer.WriteLine($"Финальный баланс: {balance}");
                writer.WriteLine(new string('-', 40));
                int count = 1;
                foreach (BankTransaction transaction in transactions)
                {
                    string operationType = transaction.Amount >= 0 ? "Пополнение" : "Снятие";
                    writer.WriteLine($"{count}. {transaction.TransactionDate:dd.MM.yyyy HH:mm:ss} | " +
                                   $"{operationType} | {Math.Abs(transaction.Amount)}");
                    count++;
                }
            }
            Console.WriteLine($"Транзакции записаны в файл: {fileName}");
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0) return;
            AddTransaction(amount);
            balance += amount;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > balance) return false;
            AddTransaction(-amount);
            balance -= amount;
            return true;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Счёт: {accountNumber}, Баланс: {balance}, Тип: {accountType}");
        }
    }
}
