using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace candn
{
    class Play
    {
        private char[] A = { ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', ' ', };
        private char player = 'X';
        private Random randint = new Random();
        private int[][] winComb = new int[][]
        {
           new int[] {0, 1, 2},
           new int[] {3, 4, 5},
           new int[] {6, 7, 8},
           new int[] {0, 3, 6},
           new int[] {1, 4, 7},
           new int[] {2, 5, 8},
           new int[] {0, 4, 8},
           new int[] {2, 4, 6}
        };
        public void BoardPrint()
        {
            for (int i = 0; i < 9; i += 3)
            {
                Console.WriteLine($"{A[i]}|{A[i + 1]}|{A[i + 2]}");
            }
        }
        public void Start()
        {
            while (true)
            {
                BoardPrint();
                char winner = CheckWinner();
                if (winner != ' ')
                {
                    BoardPrint();
                    Console.WriteLine($"выиграл {winner}");
                    break;
                }
                int h = 0;
                for (int i = 0; i < 9; i++)
                {
                    if (A[i] != ' ')
                    {
                        h++;
                    }
                }
                if (h == 9)
                {
                    Console.WriteLine("Ничья");
                    break;
                }
                if (player == 'X')
                {
                    Player();
                }
                else
                {
                    Bot();
                }
                if (player == 'X')
                {
                    player = 'O';
                } else
                {
                    player = 'X';
                }
            }

        }
        private char CheckWinner()
        {
            foreach (var combo in winComb)
            {
                if (A[combo[0]] == A[combo[1]] && A[combo[1]] == A[combo[2]] && A[combo[2]] != ' ')
                {
                    return A[combo[0]];
                }
            }
            return ' ';
        }
        private void Player()
        {
            bool f = false;
            while (!f)
            {
                Console.WriteLine("введите чилсло от 1 до 9 (каждая клетка пронумерована )");
                int input = int.Parse(Console.ReadLine());
                int move = input - 1;
                if (A[move] == ' ')
                {
                    A[move] = player;
                    f = true;
                }
                else
                {
                    Console.WriteLine("клетка занята");
                }
            }
        }
        private void Bot()
        {
            Console.WriteLine("ход бота (O)");
            List<int> e = new List<int>();
            for (int i = 0; i < 9; i++)
                if (A[i] == ' ')
                    e.Add(i);
            int moveIndex = randint.Next(e.Count);
            int move = e[moveIndex];
            Console.WriteLine($"бот выбрал {moveIndex + 1}");
            A[move] = player;
        }
    }
}
