using System;
using System.Collections.Generic;
using System.Linq;
using static Bai09;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 12: Dem so sinh vien dat (Score >= 7)
*/

class Bai12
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

        int soSinhVienDat = students.Count(s => s.Score >= 7);

        Console.WriteLine("So sinh vien dat: " + soSinhVienDat);
    }
}