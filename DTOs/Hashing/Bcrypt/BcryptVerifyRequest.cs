namespace Encrypto.DTOs.Hashing.Bcrypt;

public sealed record BcryptVerifyRequest(string Value, string Hash);
