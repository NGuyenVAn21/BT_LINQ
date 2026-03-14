using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 5: Binh phuong cac so bang LINQ
*/

class Bai05
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

        var ketQua = numbers.Select(n => n * n);

        Console.WriteLine("Danh sach binh phuong:");

        foreach (var n in ketQua)
        {
            Console.WriteLine(n);
        }
    }
}