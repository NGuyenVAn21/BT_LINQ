using System;
using System.Collections.Generic;
using System.Linq;

/*
Ma sinh vien: 23115053122248
Ten sinh vien: Nguyen Dinh Van
Lop: 225LTC01
Bai 9: Lay danh sach ten sinh vien bang LINQ
*/

class Bai09
{
    public class Student
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public double Score { get; set; }
    }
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

        var names = students.Select(s => s.Name);

        Console.WriteLine("Danh sach ten sinh vien:");

        foreach (var name in names)
        {
            Console.WriteLine(name);
        }
    }
}