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
            Bank_ac input_info = new Bank_ac();
            Console.Write("Введите имя баланса:");
            string input_name = Console.ReadLine();
            Console.Write("Ввидите начальный балланс:");
            if (int.TryParse(Console.ReadLine(), out int input_bala) == false) {
                Console.WriteLine("Ошибка:Не корректный ввод.");
                return;
            }
            input_info.Name = input_name;
            input_info.Balans = input_bala;
            input_info.Depos(1000);
            input_info.Withdraw(1000);
            input_info.Withdraw(1000);


        }
    }
}
