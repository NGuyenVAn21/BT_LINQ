using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 6: Dem so chan bang LINQ
*/

class Bai06
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        int soChan = numbers.Count(n => n % 2 == 0);

        Console.WriteLine("So luong so chan: " + soChan);
    }
}