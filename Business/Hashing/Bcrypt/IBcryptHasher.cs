namespace Encrypto.Business.Hashing.Bcrypt;

public interface IBcryptHasher
{
    string Hash(string value);
    bool Verify(string value, string hash);
}
