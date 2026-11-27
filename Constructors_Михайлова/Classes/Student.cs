using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructors_Михайлова.Classes
{
    public class Student
    {
        public string Firstname = "Марина";
        public string Lastname = "Михайлова";
        public string Surname = "Витальевна";
        public bool Scholarship = false;
        public int Course = 4;

        public Student(string Firstname, string Lastname, string Surname)
        {
            this.Firstname = Firstname;
            this.Lastname = Lastname;
            this.Surname = Surname;
        }

        public Student(string Firstname, string Lastname, string Surname, bool Scholarship)
            : this(Firstname, Lastname, Surname)
        {
            this.Scholarship = Scholarship;
        }

        public Student(string Firstname, string Lastname, string Surname, bool Scholarship, int Course)
            : this(Firstname, Lastname, Surname, Scholarship)
        {
            this.Course = Course;
        }

        public string GetFIO()
        {
            return $"{Lastname} {Firstname} {Surname}";
        }
    }
}
