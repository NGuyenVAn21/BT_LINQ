using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 7: Kiem tra co so lon hon 10 bang LINQ Any()
*/

class Bai07
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 11 };

        bool ketQua = numbers.Any(n => n > 10);

        Console.WriteLine("Co so lon hon 10 khong: " + ketQua);
    }
}