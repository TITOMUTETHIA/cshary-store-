using System;

namespace Delegates;

public static class AccountCalculations
{
    // Method to calculate compound interest
    public static double CalculateCompoundInterest(double principal, double annualRate, double years)
    {
        return principal * Math.Pow(1 + annualRate, years) - principal;
    }

    // Method to validate account number
    public static bool ValidateAccountNumber(int accountNumber)
    {
        // An 8-digit number is between 10,000,000 and 99,999,999
        return accountNumber >= 10_000_000 && accountNumber <= 99_999_999;
    }

    // Method to calculate transaction fee, for things like bank checks or wire transfers
    public static double CalculateTransactionFee(double amount, double transactionRate, double maxTransactionFee)
    {
        return ApplyFeeWithCap(amount, transactionRate, maxTransactionFee);
    }

    // Method to calculate overdraft fee
    public static double CalculateOverdraftFee(double amountOverdrawn, double overdraftRate, double maxOverdraftFee)
    {
        return ApplyFeeWithCap(amountOverdrawn, overdraftRate, maxOverdraftFee);
    }

    // Private helper to centralize capped fee logic
    private static double ApplyFeeWithCap(double amount, double rate, double maxFee)
    {
        double fee = amount * rate;
        return Math.Min(fee, maxFee);
    }

    // Method to calculate the value of currency after foreign exchange 
    public static double ReturnForeignCurrency(double amount, double exchangeRate)
    {
        return amount * exchangeRate;
    }
}
