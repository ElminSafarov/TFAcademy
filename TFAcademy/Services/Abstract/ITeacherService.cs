using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public interface ITeacherService
    {
        public void CreateTeacher(Teacher teacher);
        public List<Teacher> GetAllTeacher();
        public Teacher GetTeacherById(int id);
        public void DeleteTeacher(int id);
        public void UpdateTeacher(int id);



        void AssignDepartment(int teacherId, int departmentId);

    }
}
