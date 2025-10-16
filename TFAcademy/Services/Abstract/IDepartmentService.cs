using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public  interface IDepartmentService
    {
        public void CreateDepartment(Department department);
        public List<Department> GetAllDepartment();
        public Department GetDepartmentById(int id);
        public void DeleteDepartment(int id);
        public void UpdateDepartment(int id);
    }
}
