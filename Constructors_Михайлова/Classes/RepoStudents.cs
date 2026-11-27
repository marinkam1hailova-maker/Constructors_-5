using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Constructors_Михайлова.Classes
{
    {
        public class RepoStudents
        {
            public static List<Student> AllStudent()
            {
                List<Student> allStudent = new List<Student>();

                allStudent.Add(new Student("Болотов", "Евгений", "Олегович"));
                allStudent.Add(new Student("Григорьев", "Роман", "Владимирович"));
                allStudent.Add(new Student("Губанов", "Георгий", "Константинович", false, 3));
                allStudent.Add(new Student("Иванова", "Алена", "Александровна", true));
                allStudent.Add(new Student("Ишутин", "Павел", "Алексеевич", false, 3));
                allStudent.Add(new Student("Ишимов", "Виктор", "Алексеевич"));
                allStudent.Add(new Student("Калмыков", "Артем", "Евгеньевич"));
                allStudent.Add(new Student("Кусакина", "Полина", "Олеговна", true));
                allStudent.Add(new Student("Ленченков", "Александр", "Дмитриевич"));
                allStudent.Add(new Student("Лесникова", "Мария", "Михайловна", true));
                allStudent.Add(new Student("Лисачева", "Татьяна", "Яковлевна"));
                allStudent.Add(new Student("Мокрушина", "Надежда", "Владимировна", true));
                allStudent.Add(new Student("Нутагаров", "Даниил", "Ринатович"));
                allStudent.Add(new Student("Нарыжный", "Даниил", "Владленович"));
                allStudent.Add(new Student("Новиков", "Арсений", "Дмитриевич", false, 3));
                allStudent.Add(new Student("Оборин", "Даниил", "Артемович"));
                allStudent.Add(new Student("Тоскачин", "Дария", "Андреевна"));
                allStudent.Add(new Student("Строев", "Денис", "Романович", true));
                allStudent.Add(new Student("Суслов", "Егор", "Владимирович"));
                allStudent.Add(new Student("Тюкалов", "Даниил", "Сергеевич", true));
                allStudent.Add(new Student("Тронин", "Александр", "Владиславович"));
                allStudent.Add(new Student("Халилов", "Дамир", "Ринатович"));
                allStudent.Add(new Student("Шестаков", "Дмитрий", "Андреевич"));

                return allStudent;
            }
        }
    }
