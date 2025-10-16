namespace TFAcademy.Entites
{
    public class Department: BaseEntity
    {
        public string? Name { get; set; }
        public ICollection<Teacher>? Teachers { get; set; }
    }
}
