namespace Encrypto.Business.Hashing.Bcrypt;

public sealed class BcryptHasher : IBcryptHasher
{
    private const int WorkFactor = 12;

    /// <summary>
    /// Hash the given value using BCrypt hashing algorithm with a specified work factor.
    /// </summary>
    /// <param name="value"></param>
    /// <returns></returns>
    public string Hash(string value)
    {
        return BCrypt.Net.BCrypt.HashPassword(value, WorkFactor);
    }

    /// <summary>
    /// Verify the given value against the provided hash using BCrypt.
    /// </summary>
    /// <param name="value"></param>
    /// <param name="hash"></param>
    /// <returns></returns>
    public bool Verify(string value, string hash)
    {
        try
        {
            return BCrypt.Net.BCrypt.Verify(value, hash);
        }
        catch (ArgumentException)
        {
            return false;
        }
        catch (BCrypt.Net.SaltParseException)
        {
            return false;
        }
    }
}
