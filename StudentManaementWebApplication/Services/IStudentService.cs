using StudentManaementWebApplication.Models;

namespace StudentManaementWebApplication.Services
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student GetStudentByRollNo(int rollNo);
        void CreateStudent(Student student, string password);
        void UpdateStudentMarks(Student student);
        void UpdateStudentStatus(int rollNo, bool isActive);
    }
}