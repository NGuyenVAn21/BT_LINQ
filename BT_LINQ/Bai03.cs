using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 3: Sap xep tang dan bang LINQ
*/

class Bai03
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<int> numbers = new List<int> { 8, 3, 1, 7, 4 };

        var ketQua = numbers.OrderBy(n => n);

        Console.WriteLine("Danh sach sau khi sap xep tang dan:");

        foreach (var n in ketQua)
        {
            Console.WriteLine(n);
        }
    }
}