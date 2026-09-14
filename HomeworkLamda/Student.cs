using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HomeworkLamda
{
    public class Student
    {
        public string Name { get; set; }
        public string StudentClass { get; set; }


        public delegate bool ClassFilter(Student student);

    }
}