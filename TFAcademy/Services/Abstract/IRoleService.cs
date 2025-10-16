using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public interface IRoleService
    {
        public void CreateRole(Role role);
        public List<Role> GetAllRole();
        public Role GetRoleById(int id);
        public void DeleteRole(int id);


    }
}
