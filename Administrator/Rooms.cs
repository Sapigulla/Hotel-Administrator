using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Administrator
{
    internal class Rooms
    {
        private Client _client;
        private int _daysRemaining;
        public bool IsTaken { get { return _daysRemaining > 0; } }

        public int PricePerDay { get; private set; }

        public Rooms(int pricePerDay)
        {
            PricePerDay = pricePerDay;
        }

        public void BecomeTaken(Client client)
        {
            _client = client;
            _daysRemaining = _client.DesiredDays;
        }
        public void BecomeEmpty()
        {
            _client = null;
        }

        public void SpendOneDay()
        {
            _daysRemaining--;
        }

        public void ShowState()
        {
            if (IsTaken)
                Console.WriteLine($"Номер занят, осталось дней: {_daysRemaining}");
            else
                Console.WriteLine($"Номер свободен, цена за день: {PricePerDay}");
        }
    }
}
