using System;
using System.Collections.Generic;
using System.Linq;
using static Bai09;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 14: Kiem tra co sinh vien rot khong
*/

class Bai14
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

        bool coSinhVienRot = students.Any(s => s.Score < 5);

        Console.WriteLine("Co sinh vien rot: " + coSinhVienRot);
    }
}