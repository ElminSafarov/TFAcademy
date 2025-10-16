namespace TFAcademy.Entites
{
    public class Teacher: BaseEntity
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public int? DepartmentId { get; set; }
        public Department? Department { get; set; } = null!;

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Group>? Groups { get; set; }
        public ICollection<Student>? Students { get; set; }

    }
}
