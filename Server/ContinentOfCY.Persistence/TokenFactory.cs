using System.Security.Cryptography;

namespace ContinentOfCY.Persistence;

public static class TokenFactory
{
    public static string Create()
    {
        return Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
    }
}
