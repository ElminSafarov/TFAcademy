namespace TFAcademy.Entites
{
    public class Student : BaseEntity
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }

        public int? GroupId { get; set; }
        public Group? Group { get; set; }

        public int UserId { get; set; }
        public User? User { get; set; }

        public ICollection<Teacher>? Teachers { get; set; }

    }
}
