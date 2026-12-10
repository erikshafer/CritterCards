using System.Security.Cryptography;
using System.Text;

namespace CritterCards;

/// <summary>
/// A name-based UUID, version 5 of RFC 9562: the same namespace and name always give the same id. Listings and
/// sealed listings are keyed by one, so a restock finds its listing with no lookup.
/// </summary>
public static class NameBasedId
{
    public static Guid For(Guid @namespace, string name)
    {
        var bytes = Encoding.UTF8.GetBytes(name);
        var input = new byte[16 + bytes.Length];
        @namespace.TryWriteBytes(input, bigEndian: true, out _);
        bytes.CopyTo(input, 16);

        var hash = SHA1.HashData(input);
        hash[6] = (byte)((hash[6] & 0x0F) | 0x50);
        hash[8] = (byte)((hash[8] & 0x3F) | 0x80);
        return new Guid(hash.AsSpan(0, 16), bigEndian: true);
    }
}
