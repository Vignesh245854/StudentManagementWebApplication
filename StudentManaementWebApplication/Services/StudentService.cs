using Microsoft.Data.SqlClient;
using StudentManaementWebApplication.Models;
using StudentManaementWebApplication.Repositories;

namespace StudentManaementWebApplication.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repo;
        private readonly IConfiguration _configuration;

        public StudentService(IStudentRepository repo, IConfiguration configuration)
        {
            _repo = repo;
            _configuration = configuration;
        }

        public List<Student> GetAllStudents()
        {
            return _repo.GetAllStudents();
        }

        public Student GetStudentByRollNo(int rollNo)
        {
            return _repo.GetByRollNo(rollNo);
        }

        public void CreateStudent(Student student, string password)
        {
            int userId = CreateStudentUser(student.RollnNumber, password);
            _repo.InsertStudent(student, userId);
        }

        private int CreateStudentUser(int rollNo, string password)
        {
            string conStr = _configuration.GetConnectionString("ConnStringMVC");

            using SqlConnection con = new SqlConnection(conStr);

            string query = @"INSERT INTO users (username, password, role)
                             OUTPUT INSERTED.UserId
                             VALUES (@u, @p, 'Student')";

            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@u", rollNo.ToString());
            cmd.Parameters.AddWithValue("@p", password);

            con.Open();
            int userId = (int)cmd.ExecuteScalar();

            return userId;
        }

        public void UpdateStudentMarks(Student student)
        {
            _repo.UpdateMarks(student);
        }

        public void UpdateStudentStatus(int rollNo, bool isActive)
        {
            _repo.UpdateStudentStatus(rollNo, isActive);
        }
    }
}