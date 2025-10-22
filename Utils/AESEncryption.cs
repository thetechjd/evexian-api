using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace api.Utils;

public static class AESEncryptionHelper
{
    private static readonly int KeySize = 32; // 256-bit key
    private static readonly int IvSize = 16;  // AES IV size

    // Generates a unique IV for each encryption
    public static string GenerateIV()
    {
        using (var rng = new RNGCryptoServiceProvider())
        {
            byte[] iv = new byte[IvSize];
            rng.GetBytes(iv);
            return Convert.ToBase64String(iv);
        }
    }

    public static string Encrypt(string plainText, string key, string iv)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = HashKeyTo32Bytes(key);
            aesAlg.IV = Convert.FromBase64String(iv);
            aesAlg.Mode = CipherMode.CBC;
            aesAlg.Padding = PaddingMode.PKCS7;

            using (ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
            {
                byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                byte[] encryptedBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                return Convert.ToBase64String(encryptedBytes);
            }
        }
    }

    public static string Decrypt(string encryptedData, string key, string iv)
    {
        using (Aes aesAlg = Aes.Create())
        {
            aesAlg.Key = HashKeyTo32Bytes(key);
            aesAlg.IV = Convert.FromBase64String(iv);
            aesAlg.Mode = CipherMode.CBC;
            aesAlg.Padding = PaddingMode.PKCS7;

            using (ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
            {
                byte[] encryptedBytes = Convert.FromBase64String(encryptedData);
                byte[] decryptedBytes = decryptor.TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
                return Encoding.UTF8.GetString(decryptedBytes);
            }
        }
    }

    // Ensures the encryption key is always 32 bytes (256-bit)
    private static byte[] HashKeyTo32Bytes(string key)
    {
        using (SHA256 sha256 = SHA256.Create())
        {
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(key));
        }
    }
}
