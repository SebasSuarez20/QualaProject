using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Quala.Shared.Utils
{

    /*================================================================================
DESCRIPCIÓN GENERAL:
HandlerEncrypt es una utilidad estática que centraliza operaciones de cifrado y 
hashing dentro de la aplicación.

Características principales:
- Genera hash SHA-256 de cadenas mediante ConvertToSha256, útil para almacenamiento 
  seguro de contraseñas.
- Permite cifrado y descifrado simétrico de texto con AES utilizando claves y vectores 
  de inicialización configurables (KEY_AES y KEY_IV).

Propósito:
Proporcionar métodos seguros y reutilizables para proteger información sensible, 
como contraseñas y datos confidenciales, dentro de la aplicación.
================================================================================*/

    public static class HandlerEncrypt
    {


        public static string KEY_AES = string.Empty;
        public static string KEY_IV = string.Empty;

        public static string ConvertToSha256(string sendTo)
        {
            // Calcular el hash SHA-256 de los datos ordenados
            byte[] bytes = Encoding.UTF8.GetBytes(sendTo);
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(bytes);
                // Convertir el hash a una cadena hexadecimal para obtener el resultado cifrado
                string hashString = BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
                return hashString;
            }
        }

        public static string Encrypt(string plainText)
        {
            using Aes aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(KEY_AES);
            aes.IV = Encoding.UTF8.GetBytes(KEY_IV);

            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);

            using MemoryStream ms = new();
            using CryptoStream cs = new(ms, encryptor, CryptoStreamMode.Write);
            using (StreamWriter sw = new(cs))
            {
                sw.Write(plainText);
            }

            return Convert.ToBase64String(ms.ToArray());
        }

        public static string Decrypt(string cipherText)
        {
            if (string.IsNullOrEmpty(cipherText))
                return string.Empty;

            byte[] cipherBytes = Convert.FromBase64String(cipherText);

            using Aes aes = Aes.Create();
            aes.Key = Encoding.UTF8.GetBytes(KEY_AES);
            aes.IV = Encoding.UTF8.GetBytes(KEY_IV);
            aes.Mode = CipherMode.CBC;
            aes.Padding = PaddingMode.PKCS7;

            using MemoryStream ms = new MemoryStream(cipherBytes);
            using CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Read);
            using StreamReader sr = new StreamReader(cs, Encoding.UTF8);

            return sr.ReadToEnd().Trim('\uFEFF'); ;
        }

    }
}
