namespace ParcelFlow.Domain.Entities.Orders;

public enum SaleType
{
    /// <summary>Paragon: VAT added to net prices.</summary>
    Receipt,

    /// <summary>Faktura VAT: VAT added, customer NIP required.</summary>
    Invoice,

    /// <summary>Net-price sale: no VAT charged.</summary>
    Net,
}
