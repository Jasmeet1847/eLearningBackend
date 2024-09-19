namespace Backend.Entities
{
    public class DemoStudent
    {
        public Guid Id { get; set; }
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentContact { get; set; }
        public int TestScore { get; set; }
        public DateOnly Dob { get; set; }
        public DateOnly DemoDate { get; set; }
        public string TeacherAssigned { get; set; }
    }
}
