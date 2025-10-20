using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace bank11._3
{
    internal class Bank_ac
    {
        private string name;
        private int balans;
        private bool er_name;
        private bool er_balans;

        public Bank_ac(int credit) { 
            Balans = credit;        
        }
        public Bank_ac() { 
        }
        public string Name {
            get { return name; }
            set {
                if (String.IsNullOrWhiteSpace(value) == true)
                {
                    Console.WriteLine("Ошибка: не корректное название.");
                    er_name = true;
                }
                else { 
                    name = value;
                    er_name = false;
                }
            }
        }
        public int Balans {
            get { return balans; }
            set {
                if (value < 0)
                {
                    Console.WriteLine("Ошибка: балланс не может быть отрицательным.");
                    er_balans = true;
                }
                else { 
                balans = value;
                er_balans = false;
                }
            }
        }

        public void Depos(int plus) {
            if (er_balans == false && er_name == false && plus > 0)
            {
                balans += plus;
                Console.WriteLine($"{name},баланс: {balans}.");
            }
        }
        public void Withdraw(int min) {
            if (er_balans == false && er_name == false && balans > 0)
            {
                balans -= min;
                Console.WriteLine($"{name},баланс: {balans}.");
            }
            else if (er_balans == false && er_name == false && balans == 0) {
                Console.WriteLine($"{name},баланс: {balans}.");
                Console.WriteLine("Баланс равен 0 введите депозит.");
            }
        }
    }
}
