using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 18: Nhom so chan va so le bang LINQ
*/

class Bai18
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var groups = numbers.GroupBy(n => n % 2 == 0 ? "So Chan" : "So Le");

        foreach (var group in groups)
        {
            Console.WriteLine(group.Key + ":");

            foreach (var n in group)
            {
                Console.WriteLine(n);
            }

            Console.WriteLine();
        }
    }
}