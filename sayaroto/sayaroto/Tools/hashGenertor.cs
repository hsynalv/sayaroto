using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace sayaroto.Tools
{
    public class hashGenertor
    {
        public static string MD5Crypto(string comeval)
        {
            MD5CryptoServiceProvider Md5 = new MD5CryptoServiceProvider();

            byte[] Bte = Encoding.UTF8.GetBytes(comeval);
            Bte = Md5.ComputeHash(Bte);

            StringBuilder sb = new StringBuilder();
            foreach (byte ba in Bte)
            {
                sb.Append(ba.ToString("x2").ToLower());
            }
            return sb.ToString();
        }
    }
}