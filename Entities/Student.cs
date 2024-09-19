namespace Backend.Entities
{
    public class Student
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Contact { get; set; }
        public DateOnly Dob { get; set; }
        public string Address { get; set; }
        public string PaymentPlan { get; set; }

        // Foreign key for the related Teacher
        public Guid TeacherId { get; set; }

        // Navigation property for the related Teacher
        public Teacher Teacher { get; set; }
    }
}
