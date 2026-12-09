using System.Security.Cryptography;
using System.Text;

namespace CritterCards.Singles;

/// <summary>
/// A listing as stocking and selling decide on it: its game and price, set by the SinglesStocked
/// that opened it, and how many are on hand. A restock adds its count, and a sale takes one off.
/// </summary>
public sealed record Listing(Guid Id, string Game, decimal Price, int OnHand)
{
    public static Listing Create(SinglesStocked stocked) =>
        new(stocked.ListingId, stocked.Game, stocked.Price, stocked.Count);

    public Listing Apply(SinglesStocked stocked) => this with { OnHand = OnHand + stocked.Count };

    public Listing Apply(SingleSold sold) => this with { OnHand = OnHand - 1 };

    /// <summary>
    /// A listing's id, derived from its game, card, set, finish and condition, so the same five
    /// always give the same id: a name-based UUID, version 5 of RFC 9562.
    /// </summary>
    public static Guid IdFor(string game, string card, string set, Finish finish, Condition condition)
    {
        var name = Encoding.UTF8.GetBytes($"{game}\n{card}\n{set}\n{finish}\n{condition}");
        var input = new byte[16 + name.Length];
        Namespace.TryWriteBytes(input, bigEndian: true, out _);
        name.CopyTo(input, 16);

        var hash = SHA1.HashData(input);
        hash[6] = (byte)((hash[6] & 0x0F) | 0x50);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
        return new Guid(hash.AsSpan(0, 16), bigEndian: true);
    }

    /// <summary>The namespace for listing ids. Fixed for good: changing it changes every listing's id.</summary>
    private static readonly Guid Namespace = new("6f1c2d8e-4b7a-4e0b-9c3d-2a5e8f1b7c40");
}
