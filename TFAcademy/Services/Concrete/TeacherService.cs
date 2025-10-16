using Microsoft.EntityFrameworkCore;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Services.Concrete
{
    public class TeacherService : ITeacherService
    {
        TfaDbContext _context;

        public TeacherService(TfaDbContext context)
        {
            _context = context;
        }

        public void AssignDepartment(int teacherId, int departmentId)
        {
            var teacher = _context.Teachers.Find(teacherId);
            if (teacher == null) throw new Exception("Teacher tapilmadi!");

            teacher.DepartmentId = departmentId;
            _context.SaveChanges();
        }

        public void CreateTeacher(Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            _context.SaveChanges();
        }

        public void DeleteTeacher(int id)
        {
            var teacher = _context.Teachers.Find(id);
            if (teacher != null)
            {
                teacher.IsDeleted = true;
                teacher.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<Teacher> GetAllTeacher()
        {
            return _context.Teachers
                          .Include(t => t.Department)
                          .Include(t => t.Students)
                          .Where(t => !t.IsDeleted)
                          .AsNoTracking()
                          .ToList();
        }

        public Teacher GetTeacherById(int id)
        {
            return _context.Teachers
                          .Include(t => t.Department)
                          .Include(t => t.Students)
                          .AsNoTracking()
                          .FirstOrDefault(t => t.Id == id && !t.IsDeleted);
        }

        public void UpdateTeacher(int teacherId)
        {
            var teacher = _context.Teachers
                          .Include(t => t.User)
                          .FirstOrDefault(t => t.Id == teacherId);

            if (teacher != null && !teacher.IsDeleted)
            {
                Console.Write("Yeni ad: ");
                var newName = Console.ReadLine()?.Trim();
                Console.Write("Yeni soyad: ");
                var newSurname = Console.ReadLine()?.Trim();

                if (!string.IsNullOrEmpty(newName)) teacher.User.Name = newName;
                if (!string.IsNullOrEmpty(newSurname)) teacher.User.Surname = newSurname;

                if (!string.IsNullOrEmpty(newName)) teacher.Name = newName;
                if (!string.IsNullOrEmpty(newSurname)) teacher.Surname = newSurname;

                teacher.UpdatedDate = DateTime.Now;
                teacher.User.UpdatedDate = DateTime.Now;

                _context.SaveChanges();
            }
        }

    }
}
