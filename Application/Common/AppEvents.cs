using BankManagementSystem.Domain.Entities;

namespace BankManagementSystem.Application.Common;

public sealed class TransactionPostedEventArgs : EventArgs
{
    public Transaction Transaction { get; }

    public TransactionPostedEventArgs(Transaction transaction)
    {
        Transaction = transaction;
    }
}

public delegate void TransactionPostedEventHandler(object? sender, TransactionPostedEventArgs e);

public static class AppEvents
{
    public static event TransactionPostedEventHandler? TransactionPosted;

    public static void RaiseTransactionPosted(Transaction transaction)
    {
        TransactionPosted?.Invoke(null, new TransactionPostedEventArgs(transaction));
    }
}
