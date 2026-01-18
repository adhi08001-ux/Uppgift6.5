using System;

class Program
{
    static void Main()
    {
        string s1 = "Programmering";
        string s2 = "Kod";
        Console.WriteLine("Längsta strängen: " + Längst(s1, s2));

        int t1 = 25;
        int t2 = 25;
        Console.WriteLine("Största talet: " + Längst(t1, t2));
    }

    static string Längst(string a, string b)
    {
        if (a.Length >= b.Length)
            return a;
        else
            return b;
    }

    static int Längst(int a, int b)
    {
        if (a >= b)
            return a;
        else
            return b;
    }
}
