namespace TFAcademy.Entites
{
    public class Group: BaseEntity
    {
        public string? Name { get; set; }
        public ICollection<Student>? Students { get; set; }
        public ICollection<Teacher>? Teachers { get; set; }
    }
}
