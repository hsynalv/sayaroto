using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace sayaroto.Tools
{
    public class doseo
    {
        public static string replace(string str)
        {
            str = str.ToLower();
            str = str.Replace("ç", "c").Replace("ı", "i").Replace("ş", "s").Replace("ğ", "g").Replace("ö", "o").Replace("ü", "u").Replace("İ", "I").Replace("Ç", "C").Replace("Ş", "S").Replace("Ğ", "G").Replace("Ö", "O").Replace("Ü", "U").Replace("+", "-").Replace(",", "-").Replace("?", "-").Replace("'", "-").Replace(" ", "-").Replace(".", "-");
            // cut and trim it
            str = str.Replace("--", "-");
            str = str.Replace("--", "-");
            if (str.Substring(0, 1) == "-")
            {
                str = str.Substring(1, str.Length - 1);
            }
            if (str.Substring(str.Length - 1) == "-")
            {
                str = str.Substring(0, str.Length - 1);
            }
            str = str.Substring(0, str.Length <= 100 ? str.Length : 100).Trim();
            return str;
        }
        static doseo()
        {

        }
    }
}