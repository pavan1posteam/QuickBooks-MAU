using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Security.Cryptography;

namespace QuickBooksMAU.Model
{
    public class EncryptDecrypt
    {
        private byte[] salt = Encoding.ASCII.GetBytes("ASISpiritsGo");

        public string Encrypt(string plainText, string KeyString)
        {
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(KeyString,salt);

            MemoryStream ms = new MemoryStream();
            StreamWriter sw = new StreamWriter(new CryptoStream(ms, new RijndaelManaged().CreateEncryptor(key.GetBytes(32), key.GetBytes(16)), CryptoStreamMode.Write));
            sw.Write(plainText);
            sw.Close();
            ms.Close();
            return Convert.ToBase64String(ms.ToArray());
        }
        public string Decrypt(string base64Text, string KeyString)
        {
            Rfc2898DeriveBytes key = new Rfc2898DeriveBytes(KeyString,salt);
            ICryptoTransform d = new RijndaelManaged().CreateDecryptor(key.GetBytes(32), key.GetBytes(16));
            byte[] bytes = Convert.FromBase64String(base64Text);
            return new StreamReader(new CryptoStream(new MemoryStream(bytes), d, CryptoStreamMode.Read)).ReadToEnd();
        }
    }
}
