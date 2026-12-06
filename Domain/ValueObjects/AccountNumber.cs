namespace BankManagementSystem.Domain.ValueObjects;

public readonly record struct AccountNumber : IComparable<AccountNumber>
{
    public string Value { get; }

    public AccountNumber(string value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 10 || !value.All(char.IsDigit))
        {
            throw new ArgumentException("Account number must be exactly 10 digits.");
        }

        Value = value;
    }

    public int CompareTo(AccountNumber other)
    {
        return string.CompareOrdinal(Value, other.Value);
    }

    public static AccountNumber Parse(string value)
    {
        return new AccountNumber(value);
    }

    public static bool TryParse(string value, out AccountNumber result)
    {
        try
        {
            result = new AccountNumber(value);
            return true;
        }
        catch (ArgumentException)
        {
            result = default;
            return false;
        }
    }

    public override string ToString()
    {
        return Value;
    }
}
