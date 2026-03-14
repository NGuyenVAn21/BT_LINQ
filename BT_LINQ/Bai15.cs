using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 15: Loai bo phan tu trung bang LINQ Distinct()
*/

class Bai15
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 1, 2, 2, 3, 4, 4, 5 };

        var ketQua = numbers.Distinct();

        Console.WriteLine("Danh sach sau khi loai bo trung:");

        foreach (var n in ketQua)
        {
            Console.WriteLine(n);
        }
    }
}