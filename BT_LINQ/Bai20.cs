using System;
using System.Collections.Generic;
using System.Linq;
using static Bai09;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 20: Top 3 sinh vien diem cao nhat
*/

class Bai20
{
    public static void Run()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Student> students = new List<Student>()
        {
            new Student{Id=1, Name="An", Score=8},
            new Student{Id=2, Name="Binh", Score=9},
            new Student{Id=3, Name="Chi", Score=7},
            new Student{Id=4, Name="Dung", Score=10},
            new Student{Id=5, Name="Lan", Score=6}
        };

        var top3 = students
                    .OrderByDescending(s => s.Score)
                    .Take(3);

        Console.WriteLine("Top 3 sinh vien diem cao:");

        foreach (var s in top3)
        {
            Console.WriteLine(s.Name + " - " + s.Score);
        }
    }
}