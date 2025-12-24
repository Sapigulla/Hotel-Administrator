using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Administrator
{
    internal class Hotel
    {
        private int _money = 0;
        private List<Rooms> _rooms = new List<Rooms>();
        private Queue<Client> _client = new Queue<Client>();

        public Hotel(int roomsCount)
        {
            Random random = new Random();

            for (int i = 0; i < roomsCount; i++)
            {
                // Стоимость одного номера в день
                _rooms.Add(new Rooms(random.Next(20, 66)));
            }

            // Очередь из клиентов
            CreateNewClients(25, random);
        }

        public void CreateNewClients(int count, Random random)
        {
            for (int i = 0; i < count; i++)
            {
                // Количество денег у клиентов
                _client.Enqueue(new Client(random.Next(200, 500), random));
            }
        }

        public void Work()
        {
            while (_client.Count > 0)
            {
                Client newClient = _client.Dequeue();
                Console.WriteLine($"Баланс отеля {_money} usd. Ждём нового клиента.");
                Console.WriteLine($"У вас новый клиент, и он хочет снять номер. Количество желаемых дней проживание: {newClient.DesiredDays} ");
                ShowAllRoomsState();

                Console.Write("\nВы предлагаете ему комноту под номером: ");
                string userInput = Console.ReadLine();

                if (int.TryParse(userInput, out int roomNumber))
                {
                    // Для коректного вывода
                    roomNumber -= 1;

                    if (roomNumber >= 0 && roomNumber < _rooms.Count)
                    {
                        if (_rooms[roomNumber].IsTaken)
                        {
                            Console.WriteLine("Этот номер занят");
                        }
                        else
                        {
                            if (newClient.CheckSolvency(_rooms[roomNumber]))
                            {
                                Console.WriteLine("Оплата прошла. Гость поселился в комнату: " + (roomNumber + 1));
                                _money += newClient.Pay();
                                _rooms[roomNumber].BecomeTaken(newClient);
                            }
                            else
                            {
                                Console.WriteLine("У клиента не хватило денег");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Вы сами не знаете за какой номер поселить клиента.");
                    }
                }
                else
                {
                    CreateNewClients(1, new Random());
                    Console.WriteLine("Неверный ввод! Повторите снова.");
                }

                Console.WriteLine("Чтобы перейти к следующему клиенту, нажмите любую клавищу.");
                Console.ReadKey();
                Console.Clear();
                SpendOneDay();
            }
        }

        private void ShowAllRoomsState()
        {
            Console.WriteLine("\nСписок всех комнат:");
            for (int i = 0; i < _rooms.Count; i++)
            {
                Console.Write(i + 1 + " - ");
                _rooms[i].ShowState();
            }
        }

        private void SpendOneDay()
        {
            foreach (var room in _rooms)
            {
                room.SpendOneDay();
            }
        }
    }
}
