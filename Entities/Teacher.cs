namespace Backend.Entities
{
    public class Teacher
    {
        public Guid Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public string Designation { get; set; }
        public string HighestQualification { get; set; }
        public string Intro { get; set; }
        public string Address { get; set; }
        public bool IsAvailable { get; set; }

        // Navigation property for related DemoStudents
        public ICollection<Student> Students { get; set; } = new List<Student>();
    }
}
