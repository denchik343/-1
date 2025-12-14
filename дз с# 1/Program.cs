using System;
using System.Collections.Generic;

namespace GradeCalculator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=============================");
            Console.WriteLine("   КАЛЬКУЛЯТОР ОЦЕНОК");
            Console.WriteLine("=============================\n");

            // 1. Ввод имени

            Console.Write(" Привет! Как тебя зовут? ");
            string userName = Console.ReadLine();
            Console.WriteLine("Привет, " + userName + "!\n");

            // 2. Ввод количества предметов (с проверкой)

            Console.Write(" Сколько у тебя всего предметов, по которым нужно посчитать средний балл? ");


            int numberOfSubjects = int.Parse(Console.ReadLine());


            if (numberOfSubjects <= 0)
            {
                Console.WriteLine("Эх, нужно ввести хотя бы 1 предмет. Не могу посчитать.");
                Console.WriteLine("Нажми любую кнопку, чтобы выйти...");
                Console.ReadKey();
                return;
            }

            // 3. Цикл для ввода каждого предмета


            for (int i = 0; i < numberOfSubjects; i++)
            {
               

                string gradeText = Console.ReadLine();
                int currentGrade = int.Parse(gradeText);



                // 4. Расчет и вывод результатов

                int a, b, c, sum;
                Console.WriteLine(" ---Теперь введи свои оценки сюда---");
                a = int.Parse(Console.ReadLine());
                b = int.Parse(Console.ReadLine());
                c = int.Parse(Console.ReadLine());
                sum = a + b + c;
                Console.WriteLine("сумма={0}", sum);

                Console.WriteLine("=============================\r\n   РЕЗУЛЬТАТЫ ДЛЯ ПОЛЬЗОВАТЕЛЯ\r\n=============================");

                
                Console.Write("твой средний балл = ");
                Console.WriteLine(sum / 3);



                // 5. Вывод совета

                Console.Write("Мой совет: ");
                if (sum >= 4.5)
                {
                    Console.WriteLine("Ты отличник, просто молодец!");
                }
                else if (sum >= 3.5)
                {
                    Console.WriteLine("Ты хорошист!");
                }
                else if (sum >= 2.5)
                {
                    Console.WriteLine("Ты троечник, но не унывай, можно подтянуться!");
                }
                else
                {
                    Console.WriteLine("Надо очень постараться, чтобы улучшить оценки!");
                }

                Console.WriteLine("\nПрограмма закончила работу. Нажми любую кнопку...");
                Console.ReadKey();
            }
        }
    }
}




