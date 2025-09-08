using System;
using System.Collections.Generic;
using System.Text;

namespace SnowSyncCoreRepository.SnowConnector
{
    public static class Utils
    {
        /// <summary>
        /// algorithm to decrypt an encrypted string
        /// </summary>
        /// <param name="encryptpwd"></param>
        /// <returns></returns>
        public static string Decryptdata(string encryptpwd)
        {
            if (string.IsNullOrEmpty(encryptpwd))
                return null;
            string decryptpwd = string.Empty;
            UTF8Encoding encodepwd = new UTF8Encoding();
            Decoder Decode = encodepwd.GetDecoder();
            byte[] todecode_byte = Convert.FromBase64String(encryptpwd);
            int charCount = Decode.GetCharCount(todecode_byte, 0, todecode_byte.Length);
            char[] decoded_char = new char[charCount];
            Decode.GetChars(todecode_byte, 0, todecode_byte.Length, decoded_char, 0);
            decryptpwd = new String(decoded_char);
            return decryptpwd;
        }

        /// <summary>
        /// algorith to encrypt a plain password
        /// </summary>
        /// <param name="password"></param>
        /// <returns></returns>
        public static string Encryptdata(string password)
        {
            if (string.IsNullOrEmpty(password))
                return null;
            string strmsg = string.Empty;
            byte[] encode = new byte[password.Length];
            encode = Encoding.UTF8.GetBytes(password);
            strmsg = Convert.ToBase64String(encode);
            return strmsg;
        }

        /// <summary>
        /// string replacements
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string ParseStringRegex(string value)
        {
            //escape forward slash are in service now not allowed due to vulnerablity
            return value.Replace("/", " ");
        }

        /// <summary>
        /// encode string parameters
        /// </summary>
        /// <param name="param"></param>
        /// <returns></returns>
        public static string ConvertStringToUTF8(string param)
        {
            byte[] data = Encoding.Default.GetBytes(param);
            return Encoding.GetEncoding(850).GetString(data);
        }
    }
}
