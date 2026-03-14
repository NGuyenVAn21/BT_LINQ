using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 19: Tim so xuat hien nhieu nhat bang LINQ
*/

class Bai19
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 2, 3, 3, 3, 4 };

        var result = numbers
                        .GroupBy(n => n)
                        .OrderByDescending(g => g.Count())
                        .First();

        Console.WriteLine("So xuat hien nhieu nhat: " + result.Key);
        Console.WriteLine("So lan xuat hien: " + result.Count());
    }
}