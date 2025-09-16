//****************************************************************
// *Практтическая работа №4                                      *
//* Выполнил: Абдуллаев Э.С.о, группа 2-ИСПд                     *
//* Задание: составить программу работы линейного алгоритма      *
//****************************************************************
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Практическая работа №4"; //заголовок работы
            Console.WriteLine("Здраствуйте!");
            Console.Write("Введите x= "); 
            double x =Convert.ToDouble(Console.ReadLine());//Ввод первой координаты
            Console.Write("Введите y= ");
            double y =Convert.ToDouble(Console.ReadLine());//Ввод второй координаты
            Console.Write("Введите x2= ");
            double x2 =Convert.ToDouble(Console.ReadLine()); //Ввод третьей координаты
            Console.Write("Введите y2= ");
            double y2 =Convert.ToDouble(Console.ReadLine());//Ввод четвёртой координаты
            double s1 = x*x + y*y; //расстояние первой координаты
            double s2 = x2*x2 + y2*y2; //расстояние второй координаты
            if (s1 > s2)
                Console.WriteLine("Первая точка ближе", s1);
            else
                if (s1 < s2)
                Console.WriteLine("Вторая точка ближе", s2); //расстояние второй координаты
            else
                Console.WriteLine("Они равны");
                Console.ReadKey();
        }
    }
}
