using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public interface IGroupService
    {
        public void CreateGroup(Group group);
        public List<Group> GetAllGroup();
        public Group GetGroupById(int id);
        public void DeleteGroup(int id);
        public void UpdateGroup(int id);
    }
}
