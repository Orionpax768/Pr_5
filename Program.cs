using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gameperson
{
    public struct Gamecharacter
    {
        //здоровье, имя, сила атаки, защита, уровень
        string name;
        uint health;
        uint power;
        uint protection;
        sbyte level;
        public Gamecharacter(string _name, uint _health, uint _power, uint _protection, sbyte _level)
        {
            name = _name;
            health = _health;
            power = _power;
            protection = _protection;
            level = _level;
        }
        public void Printinfo() //Вывод информации на экран
        {
            Console.WriteLine($"Информация о персонаже: \n" +
                $"\t\nИмя: {name}" +
                $"\t\nздоровье: {health}" +
                $"\t\nсила атаки: {power}" +
                $"\t\nзащита: {protection}" + 
                $"\t\nуровень: {level}");
            BadEvents();
            Attack();
        }
        void BadEvents() //негативнно влияет на здоровье
        {
            Random rnd = new Random();
            int badEvent = rnd.Next(0, 3);
            switch (badEvent)
            {
                case 0:
                    Console.WriteLine("\t\nЧувак, у тебя кровочение. После тяжёлого бухича, ты упал головой вниз, красава!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 3;
                    }
                    break;
                case 1:
                    Console.WriteLine("\t\nУ вас отравление. Нефиг пить не закусывая!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 1;
                    }
                    break;
                case 2:
                    Console.WriteLine("\t\nВы заболели. Выпей пиво!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 1;    
                    }
                    break;
            }
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Внимание! У вас понижен уровень здоровья. {health}");
        }
        void Attack()
        {
            Random rnd = new Random();
            int targetDefence = rnd.Next(0, (int) health+10);
            int damage = (int)power - targetDefence;
            Console.ForegroundColor = ConsoleColor.Green;
            if (damage == 0)
            {
                Console.WriteLine("Броня не пробита!");
            }
            if (damage < 3)
            {
                Console.WriteLine($"Вы нанесли: {damage}");
            }
            else 
            {
                Console.WriteLine($"Молодцы! Вы нанесли: {damage}");
            }
        }
        void Recovery() 
        {
            Random rnd = new Random();
            int badEvent = rnd.Next(0, 3);
            switch (badEvent)
            {
                case 0:
                    Console.WriteLine("\t\nЧувак, у тебя кровочение. После тяжёлого бухича, ты упал головой вниз, красава!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 3;
                    }
                    break;
                case 1:
                    Console.WriteLine("\t\nУ вас отравление. Нефиг пить не закусывая!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 1;
                    }
                    break;
                case 2:
                    Console.WriteLine("\t\nВы заболели. Выпей пиво!");
                    for (int i = 0; i <= 10; i++)
                    {
                        health -= 1;
                    }
                    break;
            }
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Gamecharacter obj = new Gamecharacter("Хогг райдер", 100, 30, 20, 1);
            obj.Printinfo();
            Console.ReadKey();
        }
    }
}
