using Microsoft.Data.SqlClient;
using StudentManaementWebApplication.Models;
using System.Data;

namespace StudentManaementWebApplication.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connection;

        public StudentRepository(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("ConnStringMVC");
        }

        //student student insertion
        public void InsertStudent(Student student, int userId)
        {
            using SqlConnection con = new SqlConnection(_connection);
            using SqlCommand cmd = new SqlCommand("InsertStudent", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_RollNumber", student.RollnNumber);
            cmd.Parameters.AddWithValue("@p_name", student.name);
            cmd.Parameters.AddWithValue("@p_maths", student.maths);
            cmd.Parameters.AddWithValue("@p_physics", student.physics);
            cmd.Parameters.AddWithValue("@p_chemistry", student.chemistry);
            cmd.Parameters.AddWithValue("@p_english", student.english);
            cmd.Parameters.AddWithValue("@p_programming", student.programming);
            cmd.Parameters.AddWithValue("@p_UserId", userId);

            con.Open();
            cmd.ExecuteNonQuery();
        }
        //operations for getall students
        public List<Student> GetAllStudents()
        {
            List<Student> list = new();

            using SqlConnection con = new SqlConnection(_connection);
            using SqlCommand cmd = new SqlCommand("DisplayStudents", con);
            cmd.CommandType = CommandType.StoredProcedure;

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Student
                {
                    RollnNumber = Convert.ToInt32(reader["RollnNumber"]),
                    name = reader["name"].ToString(),
                    maths = Convert.ToInt32(reader["maths"]),
                    physics = Convert.ToInt32(reader["physics"]),
                    chemistry = Convert.ToInt32(reader["chemistry"]),
                    english = Convert.ToInt32(reader["english"]),
                    programming = Convert.ToInt32(reader["programming"]),
                    is_active = Convert.ToBoolean(reader["is_active"]),
                    username = reader["username"]?.ToString(),
                    role = reader["role"]?.ToString()
                });
            }

            return list;
        }
        //search done by rollno
        public Student GetByRollNo(int rollNo)
        {
            Student student = null;

            using SqlConnection con = new SqlConnection(_connection);
            using SqlCommand cmd = new SqlCommand("SearchStudentByRollNo", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@p_RollNumber", rollNo);

            con.Open();
            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                student = new Student
                {
                    RollnNumber = Convert.ToInt32(reader["RollnNumber"]),
                    name = reader["name"].ToString(),
                    maths = Convert.ToInt32(reader["maths"]),
                    physics = Convert.ToInt32(reader["physics"]),
                    chemistry = Convert.ToInt32(reader["chemistry"]),
                    english = Convert.ToInt32(reader["english"]),
                    programming = Convert.ToInt32(reader["programming"]),
                    is_active = Convert.ToBoolean(reader["is_active"])
                };
            }

            return student;
        }
        //update marks
        public void UpdateMarks(Student student)
        {
            using SqlConnection con = new SqlConnection(_connection);
            using SqlCommand cmd = new SqlCommand("UpdateStudentMarks", con);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@p_RollNumber", student.RollnNumber);
            cmd.Parameters.AddWithValue("@p_maths", student.maths);
            cmd.Parameters.AddWithValue("@p_physics", student.physics);
            cmd.Parameters.AddWithValue("@p_chemistry", student.chemistry);
            cmd.Parameters.AddWithValue("@p_english", student.english);
            cmd.Parameters.AddWithValue("@p_programming", student.programming);

            con.Open();
            cmd.ExecuteNonQuery();
        }
        //update the student status
        public void UpdateStudentStatus(int rollNo, bool isActive)
        {
            using SqlConnection con = new SqlConnection(_connection);
            using SqlCommand cmd = new SqlCommand(
                "UPDATE students SET is_active = @status WHERE RollnNumber = @rollNo",
                con);

            cmd.Parameters.AddWithValue("@status", isActive);
            cmd.Parameters.AddWithValue("@rollNo", rollNo);

            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
