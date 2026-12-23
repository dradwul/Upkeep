namespace Upkeep.Models;

/// <summary>
/// The advance sale of Upkeep Plus. Everything here is public. The sale is closed, and not mentioned in the app,
/// until every field that the law or the buyer needs is filled in, and it closes by itself on the delivery date.
/// </summary>
public static class PlusOffer
{
    /// <summary>Must match the price in Stripe.</summary>
    public const int PriceKr = 299;

    /// <summary>The payment link from Stripe, https://buy.stripe.com/…</summary>
    public static readonly string PaymentLink = "";

    /// <summary>The last day the buyer gets access. After that, everyone who has paid gets the money back.</summary>
    public static readonly DateOnly? DeliveryDate = null;

    /// <summary>
    /// The form for cancelling a purchase. It must ask for name, purchase and e-mail, have a confirm step,
    /// and send a receipt with the time to the buyer at once (lag 2005:59, 2 kap. 10 a §).
    /// </summary>
    public static readonly string CancelLink = "";

    public static readonly string SellerName = "";
    public static readonly string OrganizationNumber = "";
    public static readonly string Address = "";
    public static readonly string Phone = "";
    public static readonly string Email = "";

    /// <summary>GoatCounter's address, https://KOD.goatcounter.com/count. Nothing is counted while it is empty.</summary>
    public static readonly string CounterUrl = "";

    public static bool IsOpen(DateOnly today) =>
        DeliveryDate > today &&
        PaymentLink.StartsWith("https://buy.stripe.com/", StringComparison.Ordinal) &&
        CancelLink.StartsWith("https://", StringComparison.Ordinal) &&
        new[] { SellerName, OrganizationNumber, Address, Phone, Email }.All(value => value.Length > 0);
}
