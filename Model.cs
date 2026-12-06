using System;

namespace FirstDesktopApp
{
    public abstract class Person
    {
        private string name;

        public Person(string name)
        {
            this.name = name;
        }

        public string GetName()
        {
            return name;
        }

        public abstract string GetSummary();
    }

    public class Student : Person
    {
        private int marks;

        public Student(string name, int marks) : base(name)
        {
            this.marks = marks;
        }

        public int GetMarks()
        {
            return marks;
        }

        public string GetStatus()
        {
            if (marks >= 50)
            {
                return "Pass";
            }
            else
            {
                return "Fail";
            }
        }

        public string GetGrade()
        {
            if (marks >= 80)
            {
                return "A";
            }
            else if (marks >= 65)
            {
                return "B";
            }
            else if (marks >= 50)
            {
                return "C";
            }
            else
            {
                return "F";
            }
        }

        public override string GetSummary()
        {
            return GetName() + " [Regular] - " + GetStatus() + " (Grade: " + GetGrade() + ")";
        }
    }

    public class ScholarshipStudent : Student
    {
        public ScholarshipStudent(string name, int marks) : base(name, marks)
        {
        }

        public string GetScholarshipStatus()
        {
            if (GetMarks() >= 80)
            {
                return "Scholarship Eligible";
            }
            else
            {
                return "No Scholarship";
            }
        }

        public override string GetSummary()
        {
            return GetName() + " [Scholarship] - " + GetStatus()
                 + " (Grade: " + GetGrade() + ") | " + GetScholarshipStatus();
        }
    }
}