
using System;
//using System.Collections.Generic;
//using System.Linq;

namespace G21
{
    class Program
    {
    
        private static readonly string[] Suits = { "крести", "треф", "буби", "пики" };
        
        private static readonly string[] Cards = { 
            "шесть", "семь", "восемь", "девять", "десять", "король", "дама", "валет", "туз" 
        };

        private static readonly int[] Points = { 6, 7, 8, 9, 10, 4, 3, 2, 1 };

        private static int GetPoint(int id)
        {
            return Points[id % 9];
        }


        private static void Main(string[] args)
        {
            var gamerCount = 2;
            var results = new int[gamerCount];
            var deck = new Deck();

            for (var gamer = 1; gamer <= gamerCount; gamer++)
            {
            
                var sum = 0;

                // Вытягиваем карту первый раз
                sum = GetCard(deck, sum);
                // Вытягиваем карту второй раз
                sum = GetCard(deck, sum);

                while (true)
                {
                    // Играем дальше?
                    Console.WriteLine("Играем? Y - да, N - нет");
                    var s = Console.ReadLine()!;

                    var s1 = s.Trim().ToLower()[0];

                    if (s1 == 'y')
                    {
                        // Вытягиваем новую карту
                        sum = GetCard(deck, sum);
                        if (sum >= 21)
                        {
                            break;
                        }
                    }
                    else
                    {
                        break;
                    }
                }
                results[gamer - 1] = sum;
            }

            var winners = Grade(results);
            

            Console.WriteLine($"Победители: [{string.Join(", ", winners)}]");
         
        }

        private static int GetCard(Deck deck, int sum)
        {
            //вытащить карту
            var id = deck.GetId();
   
            var cardPoints = GetPoint(id); 
            var name = deck.GetName(id);
            
            int sum2 = sum + cardPoints;
            Console.WriteLine($"{name}, сумма очков = {sum2}");
            
            return sum2;
        }

    

        static List<int> Grade(int[] results)
        {
            // Вариант 1. Используем цикл (Классический подход)
            int max = 0;
            foreach (var result in results)
            {
                if (result <= 21 && result > max)
                {
                    max = result;
                }
            }


            // Получаем список игроков с такими очками
            List<int> winners = new List<int>();
            for (int i = 0; i < results.Length; i++)
            {
                if (results[i] == max && max > 0) // max > 0 проверка на случай, если все проиграли
                {
                    winners.Add(i);
                }
            }

            return winners;
        }


        private class Deck
        {
            
            private bool[] exists = new bool[36];
            private Random random = new Random();

            public Deck()
            {
                // Заполняем колоду (true)
                for (int i = 0; i < exists.Length; i++) exists[i] = true;
            }

            public int GetId()
            {
                while (true)
                {
                    int i = random.Next(0, 36); // (0..35)
                    if (exists[i])
                    {
                        exists[i] = false;
                        return i;
                    }
                }
            }

            public string GetName(int id)
            {
                // Доступ к статическим массивам внешнего класса Program
                int point = Program.GetPoint(id);
                
                // Логика склонения окончаний
                string pointName = GetPointName(point);

                return $"{pointName}, {Program.Cards[id % 9]}, {Program.Suits[id / 9]}";
            }

            private string GetPointName(int point)
            {
                // Аналог when из Kotlin
                switch (point)
                {
                    case 0: return "очко";
                    case int n when (n >= 1 && n < 4): return "очка";
                    default: return "очков";
                }
            }
        }
    }
}