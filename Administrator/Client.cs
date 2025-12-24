using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Administrator
{
    internal class Client
    {
        private int _money;
        private int _moneyToPay;

        public int DesiredDays { get; private set; }

        public Client(int money, Random random)
        {
            // Количество клиентов
            _money = money;
            DesiredDays = random.Next(1, 11);
        }

        public bool CheckSolvency(Rooms rooms)
        {
            _moneyToPay = DesiredDays * rooms.PricePerDay;
            if (_money >= _moneyToPay)
            {
                return true;
            }
            else
            {
                _moneyToPay = 0;
                return false;
            }
        }

        public int Pay()
        {
            _money -= _moneyToPay;
            return _moneyToPay;
        }
    }
}
