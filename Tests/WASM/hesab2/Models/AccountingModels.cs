namespace Hesab2.Models;

public enum ContactKind { Customer, Supplier, Both }
public enum InvoiceKind { Sales, Purchase }
public enum PaymentMethod { Cash, Bank }

public sealed class Contact
{
    public string Id { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public ContactKind Kind { get; set; }
    public string Phone { get; set; } = "";
    public string Address { get; set; } = "";
    public string Notes { get; set; } = "";
    public bool IsActive { get; set; } = true;
}

public sealed class Product
{
    public string Id { get; set; } = "";
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "عدد";
    public decimal PurchasePrice { get; set; }
    public decimal SalePrice { get; set; }
    public decimal StockOnHand { get; set; }
    public decimal AverageCost { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class InvoiceLineInput
{
    public string ProductId { get; set; } = "";
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}

public sealed class InvoiceLine
{
    public string ProductId { get; set; } = "";
    public string ProductCode { get; set; } = "";
    public string ProductName { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
    public decimal CostUnitPrice { get; set; }
    public decimal Total { get; set; }
}

public sealed class Invoice
{
    public string Id { get; set; } = "";
    public string Number { get; set; } = "";
    public InvoiceKind Kind { get; set; }
    public string ContactId { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string Date { get; set; } = "";
    public string Notes { get; set; } = "";
    public List<InvoiceLine> Lines { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal Discount { get; set; }
    public decimal Total { get; set; }
}

public sealed class Payment
{
    public string Id { get; set; } = "";
    public string Number { get; set; } = "";
    public string InvoiceId { get; set; } = "";
    public string InvoiceNumber { get; set; } = "";
    public string ContactId { get; set; } = "";
    public string ContactName { get; set; } = "";
    public string Date { get; set; } = "";
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public string Reference { get; set; } = "";
}

public sealed class JournalLineInput
{
    public string AccountCode { get; set; } = "1001";
    public string ContactId { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Description { get; set; } = "";
}

public sealed class JournalLine
{
    public string AccountCode { get; set; } = "";
    public string AccountName { get; set; } = "";
    public string ContactId { get; set; } = "";
    public string ContactName { get; set; } = "";
    public decimal Debit { get; set; }
    public decimal Credit { get; set; }
    public string Description { get; set; } = "";
}

public sealed class JournalEntry
{
    public string Id { get; set; } = "";
    public string Number { get; set; } = "";
    public string Date { get; set; } = "";
    public string Description { get; set; } = "";
    public string Source { get; set; } = "سند دستی";
    public List<JournalLine> Lines { get; set; } = new();
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
}

public sealed class AccountDefinition
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public string Category { get; set; } = "";
    public bool NormalDebit { get; set; }
}

public sealed class TrialBalanceRow
{
    public AccountDefinition Account { get; set; } = new();
    public decimal TotalDebit { get; set; }
    public decimal TotalCredit { get; set; }
    public decimal BalanceDebit { get; set; }
    public decimal BalanceCredit { get; set; }
}

public sealed class ContactBalance
{
    public Contact Contact { get; set; } = new();
    public decimal Receivable { get; set; }
    public decimal Payable { get; set; }
}

public sealed class InvoiceSummary
{
    public Invoice Invoice { get; set; } = new();
    public decimal Paid { get; set; }
    public decimal Remaining { get; set; }
}

public sealed class DashboardSummary
{
    public decimal CashAndBank { get; set; }
    public decimal Receivables { get; set; }
    public decimal Payables { get; set; }
    public decimal InventoryValue { get; set; }
    public decimal SalesThisMonth { get; set; }
    public decimal PurchasesThisMonth { get; set; }
    public decimal Revenue { get; set; }
    public decimal CostOfSales { get; set; }
    public decimal GeneralExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public int ContactCount { get; set; }
    public int ProductCount { get; set; }
    public int UnpaidInvoiceCount { get; set; }
}

public sealed class StockDelta
{
    public string ProductId { get; set; } = "";
    public decimal NewOnHand { get; set; }
    public decimal NewAverageCost { get; set; }
}

public sealed class PostedInvoice
{
    public Invoice Invoice { get; set; } = new();
    public JournalEntry Journal { get; set; } = new();
    public List<StockDelta> StockDeltas { get; set; } = new();
}

public sealed class PostedPayment
{
    public Payment Payment { get; set; } = new();
    public JournalEntry Journal { get; set; } = new();
}

public sealed class PostedStockAdjustment
{
    public StockDelta StockDelta { get; set; } = new();
    public JournalEntry Journal { get; set; } = new();
}
