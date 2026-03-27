using System;
using System.Linq;
using System.Text;

namespace str2stack;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: str2stack <string>");
            return;
        }

        var input = string.Join(" ", args);
        var bytes = Encoding.ASCII.GetBytes(input).ToList();



        bytes.Add(0x00);
        if ((bytes.Count - 1) % 8 == 0)
        {
            for (int i = 0; i < 7; i++)
            {
                bytes.Add(0x00);
            }
        }

        while (bytes.Count % 8 != 0)
        {
            bytes.Add(0x00);
        }



        Console.WriteLine($"[*] String: {input}");
        Console.WriteLine($"[*] Total blocks: {bytes.Count / 8}\n");

        for (int i = bytes.Count - 8; i >= 0; i -= 8)
        {
            var block = bytes.GetRange(i, 8);
            block.Reverse();

            string hex = string.Join("", block.Select(b => b.ToString("x2")));
            Console.WriteLine($"0x{hex}");
        }
    }
}