using System.Security.Cryptography;
using System.Text;

namespace Utility;

public static class Hash
{
    public static string Sha256(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
