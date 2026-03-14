using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 16: Tinh tong cac so bang LINQ
*/

class Bai16
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        int tong = numbers.Sum();

        Console.WriteLine("Tong cac so: " + tong);
    }
}