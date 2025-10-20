using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank11._3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Bank_ac input_info = new Bank_ac(5000);

            input_info.Depos(1000);
            input_info.Withdraw(1000);
            input_info.Withdraw(1000);


        }
    }
}
