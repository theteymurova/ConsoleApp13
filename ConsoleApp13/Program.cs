//task 1
using System;
using System.Security.Cryptography;
class Student
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string Group { get; set; }

    public Student(string name, int age, string group)
        {
         Name = name;
        Age = age;
        Group = group;
        }
    public void Introduce() { 
        Console.WriteLine ( $"Ad Soyad: {Name}, Yas: {Age}, Qrup: {Group} ");
    }
}
class proqram
{ 
static void Main()
    {
        Student s1  = new Student();
        s1. student Name = ""
    }
