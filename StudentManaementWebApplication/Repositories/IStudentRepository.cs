using StudentManaementWebApplication.Models;

namespace StudentManaementWebApplication.Repositories
{
    public interface IStudentRepository
    {
        void InsertStudent(Student student, int userId);
        List<Student> GetAllStudents();
        Student GetByRollNo(int rollNo);
        void UpdateMarks(Student student);
        void UpdateStudentStatus(int rollNo, bool isActive);
    }
}