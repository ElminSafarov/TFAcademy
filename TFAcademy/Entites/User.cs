namespace TFAcademy.Entites
{
    public class User : BaseEntity
    {
        public string Name { get; set; }
        public string Surname { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Password { get; set; }


        public int RoleId { get; set; }
        public Role? Role { get; set; }

        public Teacher? Teacher { get; set; }
        public Student? Student { get; set; }
    }
}
