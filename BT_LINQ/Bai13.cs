using System;
using System.Collections.Generic;
using System.Linq;
using static Bai09;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 13: Lay sinh vien dau tien co diem > 7
*/

class Bai13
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

        var student = students.FirstOrDefault(s => s.Score > 7);

        Console.WriteLine("Sinh vien dau tien co diem > 7:");

        Console.WriteLine(student.Name + " - " + student.Score);
    }
}