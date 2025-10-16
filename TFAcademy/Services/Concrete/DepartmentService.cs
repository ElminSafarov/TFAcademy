using Castle.Core.Resource;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Services.Concrete
{
    public class DepartmentService : IDepartmentService
    {
        TfaDbContext _context;

        public DepartmentService(TfaDbContext context)
        {
            _context = context;
        }



        public void CreateDepartment(Department department)
        {
            _context.Departments.Add(department);
            _context.SaveChanges();
        }



        public void DeleteDepartment(int id)
        {
            var department = _context.Departments.Find(id);
            if (department != null)
            {
                department.IsDeleted = true;
                department.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }


        public List<Department> GetAllDepartment()
        {
            return _context.Departments.Where(c => !c.IsDeleted).ToList();
            _context.SaveChanges();
        }



        public Department GetDepartmentById(int id)
        {
            return _context.Departments.Find(id);
            _context.SaveChanges();
        }

        public void UpdateDepartment(int id)
        {
            var department = _context.Departments.Find(id);
            if (department != null && !department.IsDeleted)
            {
                Console.Write("Yeni ad daxil edin: ");
                string newName = Console.ReadLine();

                department.Name = newName;

                department.UpdatedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }
    }
}
