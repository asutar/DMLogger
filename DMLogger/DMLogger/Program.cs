using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DMLogger
{
    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Logger.Instance.Info("Application started");

                Logger.Instance.Info("User {0} logged in", "Amar");

                try
                {
                    int x = 0;
                    int y = 10 / x;
                }
                catch (Exception ex)
                {
                    Logger.Instance.Error(ex, "Calculation error");
                }

                //Console.WriteLine("Done. Check Logs folder.");
                //Console.ReadKey();
            }
        }
    }
}
