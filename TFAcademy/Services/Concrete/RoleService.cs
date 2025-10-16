using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Services.Concrete
{
    public class RoleService : IRoleService
    {
        TfaDbContext _context;

        public RoleService(TfaDbContext context)
        {
            _context = context;
        }

        public void CreateRole(Role role)
        {
            _context.Roles.Add(role);
            _context.SaveChanges();
        }

        public void DeleteRole(int id)
        {
            var role = _context.Roles.Find(id);
            if (role != null)
            {
                role.IsDeleted = true;
                role.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<Role> GetAllRole()
        {
            return _context.Roles.Where(c => !c.IsDeleted).ToList();
            _context.SaveChanges();
        }

        public Role GetRoleById(int id)
        {
            return _context.Roles.Find(id);
            _context.SaveChanges();
        }
    }
}
