namespace CritterCards.Credit;

/// <summary>
/// A customer, as store credit knows one: by a customer id derived from their phone number, so the events hold only
/// the id and the same phone always gives the same id.
/// </summary>
public static class Customer
{
    /// <summary>A customer's id: a name-based UUID, version 5 of RFC 9562, of their phone number, in a namespace of its own.</summary>
    public static Guid IdFor(string phone) => NameBasedId.For(Namespace, phone);

    /// <summary>The namespace for customer ids. Fixed for good: changing it changes every customer's id.</summary>
    private static readonly Guid Namespace = new("2534cc94-c0c8-4230-a8de-44ec760d0c70");
}
