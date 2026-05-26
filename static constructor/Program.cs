using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_constructor
{
    class student
    {
        int sid;
        string name;
        static string college;
        public student(int sid,string sname)
        {
            this.sid = sid;
            this.name = sname;
        }
        static student()
        {
            college = "JNTU";
        }
        public void studentdisplay()
        {
            Console.WriteLine("student id is" + sid);
            Console.WriteLine("std name is" + name);
        }
        public static void collegedisplay()
        {
            Console.WriteLine("college name is" + college);
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student(1, "ABC");
            obj. studentdisplay();
            student sobj = new student(2, "xyz");
            sobj.studentdisplay();
            student s = new student(3, "JKL");
            s.studentdisplay();
            student.collegedisplay();
        }
    }
}
