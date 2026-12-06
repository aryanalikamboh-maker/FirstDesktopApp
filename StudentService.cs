using System.Collections.Generic;

namespace FirstDesktopApp
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();

        public void AddStudent(Student s)
        {
            if (s != null)
            {
                students.Add(s);
            }
        }

        public List<Student> GetAllStudents()
        {
            return students;
        }
    }
}