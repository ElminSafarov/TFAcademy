namespace TFAcademy.Entites
{
    public class Role: BaseEntity
    {
        public string? Name { get; set; }
        public ICollection<User>? Users { get; set; }
    }
}
