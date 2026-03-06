using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace prakt13_Evsyukov
{
    class Program
    {
        static void Main(string[] args)
        {
            ArrayList list = new ArrayList();
            list.Add(4.5);
            list.Add(18);
            list.AddRange(new string[] { "Студент", "Петров" });
            foreach (object e in list)
            {
                Console.WriteLine(e);
            }
            list.RemoveAt(0);
            list.Reverse();
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }
            ArrayList list2 = new ArrayList();
            list2.AddRange(new string[] { "1", "2", "3", "4", "5", "6", "7", "8", "9", "0" });
            Console.Write("\nВведите индекс n1 для вставки новой коллекции: ");
            int n1;
            while (!int.TryParse(Console.ReadLine(), out n1) || n1 < 0 || n1 > list.Count)
            {
                Console.Write($"Введите корректный индекс от 0 до {list.Count}: ");
            }
            list.InsertRange(n1, list2);
            Console.WriteLine($"Список после вставки на позицию {n1}:");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }
            int n = n1 / 2;
            Console.Write($"Введите количество элементов для удаления с позиции {n}: ");
            int k;
            while (!int.TryParse(Console.ReadLine(), out k) || k < 0 || n + k > list.Count)
            {
                Console.Write($"Введите корректное число (от 0 до {list.Count - n}): ");
            }
            list.RemoveRange(n, k);
            Console.WriteLine($"Список после удаления {k} элементов от позиции {n}");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list[i]);
            }
            Console.ReadLine();
        }
    }
}
