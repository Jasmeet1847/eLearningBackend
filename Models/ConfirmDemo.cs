namespace Backend.Models
{
    public class ConfirmDemo
    {
        //public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentContact { get; set; }
        public List<string> SelectedCourses { get; set; }
        public int? TestScore { get; set; }
        public string Dob { get; set; }
        public string DemoDate { get; set; }    
        public string SlotTime { get; set; }
        public string TeacherAssigned { get; set; }
        public string TeacherEmail { get; set; }
    }
}
