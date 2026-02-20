namespace StudentManaementWebApplication.Models
{
 //student data's
    public class Student
    {
        public int RollnNumber { get; set; }
        public string? name { get; set; }
        public int maths { get; set; }
        public int physics { get; set; }
        public int chemistry { get; set; }
        public int english { get; set; }
        public int programming { get; set; }
        public bool is_active { get; set; }

        public string? username { get; set; }
        public string? role { get; set; }
    }
}
