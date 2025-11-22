using System.Text;
using System.Security.Cryptography;

namespace Archideco.Helper;

public class MDFiveCreator
{
    public static string CreateHashedText(string plainText) 
    {
        using (MD5 md5 = MD5.Create()) 
        {
            byte[] plainTextArray = Encoding.UTF8.GetBytes(plainText);
            byte[] hashArray = md5.ComputeHash(plainTextArray);

            StringBuilder sb = new StringBuilder();

            foreach (byte b in hashArray)
            {
                sb.Append(b.ToString("x2").ToLower());
            }

            return sb.ToString();
        }
    }
}
