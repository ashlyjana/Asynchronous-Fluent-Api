namespace AspAct.Models.Domain
{
    public class Student
    {
        public Guid StudentId { get; set; }
        public string  StudentNo { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }

        // Navigation property
        public List<Enrollment>? Enrollments { get; set; }

    }
}
