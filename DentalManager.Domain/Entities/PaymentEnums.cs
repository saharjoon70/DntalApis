namespace DentalManager.Domain.Entities;

public enum InvoiceStatus : byte
{
    Unpaid = 1,
    Partial = 2,
    Paid = 3
}

public enum ChequeStatus : byte
{
    Pending = 1,
    Passed = 2,
    Bounced = 3
}

public enum InstallmentStatus : byte
{
    Pending = 1,
    Paid = 2,
    Overdue = 3
}

public enum PaymentAccountType : byte
{
    Card = 1,
    Pos = 2
}

public enum DiscountValueType : byte
{
    Percent = 1,
    Amount = 2
}