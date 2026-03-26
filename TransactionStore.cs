using System.Collections.Generic;

namespace ExpenseTracker_WinformsUI
{
    public static class TransactionStore
    {
        private static readonly List<Transaction> _transactions = new List<Transaction>();

        public static IReadOnlyList<Transaction> Transactions => _transactions.AsReadOnly();

        public static void Add(Transaction txn)
        {
            _transactions.Add(txn);
        }

        public static void Clear()
        {
            _transactions.Clear();
        }
    }
}
