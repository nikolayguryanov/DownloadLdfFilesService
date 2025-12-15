using System;
using System.Security.Cryptography;
using System.Text;

namespace downloadLDFFilesService
{
    internal static class clsCryptography
    {
        public static string Encrypt(string password)
        {
            try
            {
                byte[] encrypted = ProtectedData.Protect(Encoding.UTF8.GetBytes(password), null, DataProtectionScope.LocalMachine);

                return Convert.ToBase64String(encrypted);
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public static string Decrypt(string encrypted)
        {
            try
            {
                byte[] decrypted = ProtectedData.Unprotect(
                    Convert.FromBase64String(encrypted),
                    null,
                    DataProtectionScope.LocalMachine
                );

                return Encoding.UTF8.GetString(decrypted);
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
