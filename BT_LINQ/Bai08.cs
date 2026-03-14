using BT_LINQ;
using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 8: Loc sinh vien diem >= 8
*/

class Bai08
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=6},
            new Student{Id=3, Name="Chi", Score=9},
            new Student{Id=4, Name="Dung", Score=7}
        };

        var ketQua = students.Where(s => s.Score >= 8);

        Console.WriteLine("Sinh vien gioi:");

        foreach (var sv in ketQua)
        {
            Console.WriteLine(sv.Name + " - " + sv.Score);
        }
    }
}