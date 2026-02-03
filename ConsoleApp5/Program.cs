using System;

class Program
{
    static void Main()
    {
        char[] b = { '1', '2', '3', '4', '5', '6', '7', '8', '9' };

        while (true)
        {
            Show(b);
            Console.Write("choose your move 1-9 :");
            int p = int.Parse(Console.ReadLine()) - 1;
            if (b[p] == 'X' || b[p] == 'O') continue;
            b[p] = 'X';

            if (Win(b, 'X')) { Show(b); Console.WriteLine("you win !"); break; }

            for (int i = 0; i < 9; i++)
                if (b[i] != 'X' && b[i] != 'O')
                {
                    b[i] = 'O';
                    break;
                }

            if (Win(b, 'O')) { Show(b); Console.WriteLine("bot win !"); break; }
        }
    }

    static void Show(char[] b)
    {
        Console.WriteLine();
        Console.WriteLine($"{b[0]} | {b[1]} | {b[2]}");
        Console.WriteLine("--+---+--");
        Console.WriteLine($"{b[3]} | {b[4]} | {b[5]}");
        Console.WriteLine("--+---+--");
        Console.WriteLine($"{b[6]} | {b[7]} | {b[8]}");
        Console.WriteLine();
    }

    static bool Win(char[] b, char p)
    {
        return
            (b[0] == p && b[1] == p && b[2] == p) ||
            (b[3] == p && b[4] == p && b[5] == p) ||
            (b[6] == p && b[7] == p && b[8] == p) ||
            (b[0] == p && b[3] == p && b[6] == p) ||
            (b[1] == p && b[4] == p && b[7] == p) ||
            (b[2] == p && b[5] == p && b[8] == p) ||
            (b[0] == p && b[4] == p && b[8] == p) ||
            (b[2] == p && b[4] == p && b[6] == p);
    }
}
