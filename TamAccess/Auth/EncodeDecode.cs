using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TamAccess.Auth
{
    public class EncodeDecode
    {
        public const string CALLIP = "callip";
        public const string BEREICH_ID = "bereich_id";
        public const string INTEGRUSERNAME = "integrusername";
        public const string GENPASSWORD = "genpassword";

        private static string ABFrom = GetFrom();
        private static string ABTo = GetTo();

        public static EncDecContext ParseRequest(System.Collections.Specialized.NameValueCollection reqParams)
        {
            string bereichId, username, password;
            var callIp = reqParams[EncodeDecode.CALLIP] ?? string.Empty;
            var callIpDec = reqParams[EncodeDecode.EncodeTam(EncodeDecode.CALLIP)] ?? string.Empty;

            if (!String.IsNullOrEmpty(callIpDec))
            {
                callIp = EncodeDecode.DecodeTam(callIpDec);
                bereichId = EncodeDecode.DecodeTam(reqParams[EncodeDecode.EncodeTam(EncodeDecode.BEREICH_ID)] ?? string.Empty);
                username = EncodeDecode.DecodeTam(reqParams[EncodeDecode.EncodeTam(EncodeDecode.INTEGRUSERNAME)] ?? string.Empty);
                password = EncodeDecode.DecodePassword(
                    EncodeDecode.DecodeTam(reqParams[EncodeDecode.EncodeTam(EncodeDecode.GENPASSWORD)] ?? string.Empty));
            }
            else
            {
                bereichId = reqParams[EncodeDecode.BEREICH_ID] ?? string.Empty;
                username = reqParams[EncodeDecode.INTEGRUSERNAME] ?? string.Empty;
                password = reqParams[EncodeDecode.GENPASSWORD] ?? string.Empty;
            }
            return new EncDecContext
            {
                callIp = callIp,
                bereichId = bereichId,
                username = username.Replace('\\','_'),
                password = password
            };
        }

        public static string EncodePassword(string password)
        {
            string pw = "";
            //for lv = len(pw_temp) to 1 step - 1
            for (int lv = password.Length-1; lv >= 0; lv--)
            {
                //  pw = pw & chr(asc(mid(pw_temp, lv, 1)) + 1)
                pw += Convert.ToChar((byte)password[lv] + 1);
            }
            //next
            return pw;
        }

        // Reverse is NOT undone on TAM-Gateway password!
        public static string DecodePassword(string password)
        {
            string pw = "";
            for (int lv = 0; lv < password.Length; lv++)
            {
                pw += Convert.ToChar((byte)password[lv] - 1);
            }
            return pw;
        }


        public static string EncodeTam(string sIn)
        {
            string code = "";

            for (int x = 0; x < sIn.Length; x++)
            {
                var y = ABFrom.IndexOf(sIn.Substring(x, 1));

                if (y < 0)
                {
                    code += sIn.Substring(x, 1);
                }
                else
                {
                    code += ABTo.Substring(y, 1);
                }
            }

            return code;
        }

        public static string DecodeTam(string sIn)
        {
            string Decode = "";

            for (int x = 0; x < sIn.Length; x++)
            {
                var y = ABTo.IndexOf(sIn.Substring(x, 1));

                if (y < 0)
                {
                    Decode += sIn.Substring(x, 1);
                }
                else
                {
                    Decode += ABFrom.Substring(y, 1);
                }
            }

            //For x = 1 to Len(sin): y = InStr(abto, Mid(sin, x, 1))
            //    If y = 0 then
            //        Decode = Decode & Mid(sin, x, 1)
            //    Else
            //        Decode = Decode & Mid(abfrom, y, 1)
            //    End If
            //Next
            return Decode;
        }

        public static string GetFrom()
        {
            var ABFrom = "";
            //For x = 0 To 25: ABFrom = ABFrom & Chr(66 + x): Next 
            for (int x = 0; x <= 25; x++)
            {
                ABFrom = ABFrom + Convert.ToChar(66 + x);
            }
            //For x = 0 To 25: ABFrom = ABFrom & Chr(98 + x): Next
            for (int x = 0; x <= 25; x++)
            {
                ABFrom = ABFrom + Convert.ToChar(98 + x);
            }
            //For x = 0 To 9: ABFrom = ABFrom & CStr(x): Next
            for (int x = 0; x <= 9; x++)
            {
                ABFrom = ABFrom + x;
            }
            return ABFrom;
        }

        public static string GetTo()
        {
            var ABFrom = GetFrom();
            //abto = Mid(abfrom, 14, Len(abfrom) - 13) & Left(abfrom, 13)
            var ABTo = ABFrom.Substring(13, ABFrom.Length - 13) + ABFrom.Substring(0, 13);
            return ABTo;
        }

        public class EncDecContext
        {
            public string callIp { get; set; }
            public string bereichId { get; set; }
            public string username { get; set; }
            public string password { get; set; }

            public override string ToString()
            {
                return "[callIp=" + callIp + ",bereichId=" + bereichId + ",username=" + username + ",pwd=" + password + "]";
            }

        }

    }
}
