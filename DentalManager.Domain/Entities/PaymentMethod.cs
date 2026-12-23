namespace DentalManager.Domain.Entities;

public class PaymentMethod
{
    public byte Id { get; set; }
    public string Code { get; set; } = "";        // cash, card, transfer, installment, cheque, deposit, refund
    public string Title { get; set; } = "";       // نقد، کارتخوان، کارت به کارت، ...
    public string Icon { get; set; } = "💰";
    public string ReceiptPrefix { get; set; } = "FAC";

    // پرچم‌های رفتاری برای توسعه بدون تغییر منطق کد
    public PaymentAccountType? RequiredAccountType { get; set; } // null | Card(1) | Pos(2)
    public bool RequiresCheque { get; set; }
    public bool CreatesInstallments { get; set; }
    public bool IsRefund { get; set; }
    public bool IsDeposit { get; set; }
    public bool AllowInInvoicePayment { get; set; } = true;
    public bool AllowInDeposit { get; set; } = false;

    public bool IsActive { get; set; } = true;
    public byte SortOrder { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}