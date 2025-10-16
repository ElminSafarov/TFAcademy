using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;


namespace TFAcademy.Services.Concrete
{
    public class GroupService : IGroupService
    {
        TfaDbContext _context;

        public GroupService(TfaDbContext context)
        {
            _context = context;
        }

        public void CreateGroup(Group group)
        {
            _context.Groups.Add(group);
            _context.SaveChanges();
        }

        public void DeleteGroup(int id)
        {
            var group = _context.Groups.Find(id);
            if (group != null)
            {
                group.IsDeleted = true;
                group.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<Group> GetAllGroup()
        {
            return _context.Groups.Where(c => !c.IsDeleted).ToList();
            _context.SaveChanges();
        }

        public Group GetGroupById(int id)
        {
            return _context.Groups.Find(id);
            _context.SaveChanges();
        }

        public void UpdateGroup(int id)
        {
            var group = _context.Groups.Find(id);
            if (group != null && !group.IsDeleted)
            {
                Console.Write("Yeni ad daxil edin: ");
                string newName = Console.ReadLine();

                group.Name = newName;

                group.UpdatedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }
    } 
}
