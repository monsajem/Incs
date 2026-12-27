using Monsajem_Incs.Database.Base;

namespace Hesab2.Models;

public enum ContactKind { Customer, Supplier, Both }
public enum InvoiceKind { Sales, Purchase }
public enum PaymentMethod { Cash, Bank }

// Persistent Monsajem records use public fields, matching the serializer used
// by DirectoryTable. Relation fields store keys/views, not copied records.
public sealed class Contact
{
    public string Id = "";
    public string Code = "";
    public string Name = "";
    public ContactKind Kind;
    public string Phone = "";
    public string Address = "";
    public string Notes = "";
    public bool IsActive = true;

    public PartOfTable<Invoice, string> Invoices = null!;
    public PartOfTable<JournalLine, string> JournalLines = null!;
}

public sealed class Product
{
    public string Id = "";
    public string Code = "";
    public string Name = "";
    public string Unit = "عدد";
    public decimal PurchasePrice;
    public decimal SalePrice;
    public decimal StockOnHand;
    public decimal AverageCost;
    public bool IsActive = true;

    public PartOfTable<InvoiceLine, string> InvoiceLines = null!;
}

// Input-only types; these are never stored as table records.
public sealed class InvoiceLineInput
{
    public string ProductId { get; set; } = "";
    public decimal Quantity { get; set; } = 1;
    public decimal UnitPrice { get; set; }
    public decimal Discount { get; set; }
}

public sealed class InvoiceLine
{
    public string Id = "";
    public PartOfTable<Invoice, string>.RelationItem Invoice;
    public PartOfTable<Product, string>.RelationItem Product;

    public decimal Quantity;
    public decimal UnitPrice;
    public decimal Discount;
    public decimal CostUnitPrice;
    public decimal Total;
}

public sealed class Invoice
{
    public string Id = "";
    public string Number = "";
    public InvoiceKind Kind;
    public PartOfTable<Contact, string>.RelationItem Contact;
    public string Date = "";
    public string Notes = "";
    public decimal Subtotal;
    public decimal Discount;
    public decimal Total;

    public PartOfTable<InvoiceLine, string> Lines = null!;
    public PartOfTable<Payment, string> Payments = null!;
    public PartOfTable<JournalEntry, string> JournalEntries = null!;
}

public sealed class Payment
{
    public string Id = "";
    public string Number = "";
    public PartOfTable<Invoice, string>.RelationItem Invoice;
    public string Date = "";
    public PaymentMethod Method;
    public decimal Amount;
    public string Reference = "";

    public PartOfTable<JournalEntry, string> JournalEntries;
}

// Input-only type used by the manual journal form.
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
    public string Id = "";
    public PartOfTable<JournalEntry, string>.RelationItem Journal;
    public PartOfTable<Contact, string>.RelationItem Contact;

    public string AccountCode = "";
    public decimal Debit;
    public decimal Credit;
    public string Description = "";
}

public sealed class JournalEntry
{
    public string Id = "";
    public string Number = "";
    public string Date = "";
    public string Description = "";
    public string Source = "سند دستی";
    public decimal TotalDebit;
    public decimal TotalCredit;

    public PartOfTable<JournalLine, string> Lines = null!;
    public PartOfTable<Invoice, string>.RelationItem Invoice;
    public PartOfTable<Payment, string>.RelationItem Payment;
}

// Read models are created on demand and are not persisted.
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
