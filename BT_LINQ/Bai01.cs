using System;
using System.Collections.Generic;
using System.Linq;

/*
Mã sinh viên: 23115053122248
Tên sinh viên: Nguyễn Đình Văn
Lớp: 225LTC01
Bài 1: Lọc số chẵn
*/

class Bai01
{
    public static void Run()
    {
        List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8 };

        var result = numbers.Where(n => n % 2 == 0);

        Console.WriteLine("Cac so chan:");

        foreach (var n in result)
        {
            Console.WriteLine(n);
        }
    }
}