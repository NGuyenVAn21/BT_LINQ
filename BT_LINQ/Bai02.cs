using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 2: Loc cac so lon hon 5
*/

class Bai02
{
    public static void Run()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var ketQua = numbers.Where(n => n > 5);

        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Cac so lon hon 5:");

        foreach (var n in ketQua)
        {
            Console.WriteLine(n);
        }
    }
}