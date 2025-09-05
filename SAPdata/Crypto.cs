using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace SAPdata
{
    internal class Crypto
    {
        private static readonly ILog logger = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);

        private const int version = 19;

        private const int shift = 7;

        internal static string Decrypt(string word)
        {
            string text = "";
            if (word.Length > 2)
            {
                string value = word.Substring(0, 2);
                try
                {
                    int num = Convert.ToInt32(value, 16);
                    string s = word.Substring(2);
                    if (num == 19)
                    {
                        s = Encoding.UTF8.GetString(Convert.FromBase64String(s));
                        for (int i = 0; i < s.Length; i++)
                        {
                            text += new string((char)(s[i] - 7), 1);
                        }

                        text = Encoding.UTF8.GetString(Convert.FromBase64String(text));
                    }
                    else
                    {
                        logger.Error("Decrypt, unsupported version: " + num);
                    }
                }
                catch (Exception ex)
                {
                    logger.Error(ex.Message, ex);
                }
            }

            return text;
        }
    }
}
