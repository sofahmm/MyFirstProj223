using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aaa
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Создание массива на 20 чисел
            int[] numbers = new int[20];
            lwjhrwfbwlrgsf
            Random random = new Random();//ГЕНЕРАТОР СЛУЧАЙНЫХ ЧИСЕЛ
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(1, 101);
            }
            Console.WriteLine("Массив: ");

            for (int i = 0; i < numbers.Length; i++)
            {
                Console.Write(numbers[i] + " ");
            }
            int min = numbers[0];
            int max = numbers[0];
            int minIndex = 0;
            int maxIndex = 0;
            int duplicates = 0;
            int second = 0;
            //1, 2
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                    minIndex = i;
                }
                if (numbers[i] > max)
                {
                    max = numbers[i];
                    maxIndex = i;
                }
            }
            //3
            for ( int i = 0; i < numbers.Length; i++)
            {
                for ( int a = i + 1; a < numbers.Length; a++)
                {
                    if (numbers[i] == numbers[a])
                    {
                        duplicates++;
                    }
                }
            }
            //4
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > second && numbers[i] < max)
                {
                    second = numbers[i];
                }
            }
            Console.WriteLine();
            Console.WriteLine($"Минимальный элемент: {min}. Максимальный элемент: {max}.");
            Console.WriteLine($"Индекс минимального элемента: {minIndex}. Индекс максимального элемента: {maxIndex}. ");
            Console.WriteLine($"Наличие дубликатов: " +(duplicates>0? "Да" : " Нет"));
            Console.WriteLine($"Второй по величине элемент: {second}. ");

        }
    }
}
