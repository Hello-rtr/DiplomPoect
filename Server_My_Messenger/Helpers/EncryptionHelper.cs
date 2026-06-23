using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Server_My_Messenger
{
    public static class EncryptionHelper
    {
        private const string Key = "HelloEmptySSG812!";

        public static string EncryptString(string plainText)
        {
            if (string.IsNullOrEmpty(plainText)) return plainText;
            var data = Encoding.UTF8.GetBytes(plainText);
            var encrypted = EncryptBytes(data);
            return Convert.ToBase64String(encrypted);
        }

        public static string DecryptString(string cipherTextBase64)
        {
            if (string.IsNullOrEmpty(cipherTextBase64)) return cipherTextBase64;
            var encrypted = Convert.FromBase64String(cipherTextBase64);
            var decrypted = DecryptBytes(encrypted);
            return Encoding.UTF8.GetString(decrypted);
        }

        // Безопасная дешифровка: если строка не Base64 или не удаётся расшифровать – возвращаем как есть
        public static string SafeDecryptString(string cipherTextBase64)
        {
            if (string.IsNullOrEmpty(cipherTextBase64)) return cipherTextBase64;
            if (!IsBase64String(cipherTextBase64))
                return cipherTextBase64;
            try
            {
                return DecryptString(cipherTextBase64);
            }
            catch
            {
                return cipherTextBase64;
            }
        }

        public static bool IsBase64String(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            s = s.Trim();
            if (s.Length % 4 != 0) return false;
            foreach (char c in s)
                if (!char.IsLetterOrDigit(c) && c != '+' && c != '/' && c != '=')
                    return false;
            return true;
        }

        public static byte[] EncryptBytes(byte[] data)
        {
            using var aes = Aes.Create();
            aes.Key = DeriveKey(Key, aes.KeySize / 8);
            aes.GenerateIV();
            using var encryptor = aes.CreateEncryptor();
            using var ms = new MemoryStream();
            ms.Write(aes.IV, 0, aes.IV.Length);
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                cs.Write(data, 0, data.Length);
            return ms.ToArray();
        }

        public static byte[] DecryptBytes(byte[] encryptedData)
        {
            using var aes = Aes.Create();
            aes.Key = DeriveKey(Key, aes.KeySize / 8);
            var iv = new byte[aes.BlockSize / 8];
            Array.Copy(encryptedData, 0, iv, 0, iv.Length);
            aes.IV = iv;
            using var decryptor = aes.CreateDecryptor();
            using var ms = new MemoryStream();
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Write))
                cs.Write(encryptedData, iv.Length, encryptedData.Length - iv.Length);
            return ms.ToArray();
        }

        private static byte[] DeriveKey(string password, int keyBytes)
        {
            using var db = new Rfc2898DeriveBytes(password, new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 }, 10000, HashAlgorithmName.SHA256);
            return db.GetBytes(keyBytes);
        }
    }
}