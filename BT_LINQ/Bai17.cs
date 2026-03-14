using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 17: Tinh trung binh cac so bang LINQ
*/

class Bai17
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        double trungBinh = numbers.Average();

        Console.WriteLine("Trung binh cac so: " + trungBinh);
    }
}