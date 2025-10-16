using System;
using System.Linq;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class SignUpHandler
    {
        public static void SignUp(
            TfaDbContext context,
            IUserService userService,
            ITeacherService teacherService,
            IStudentService studentService)
        {
            Console.Clear();
            Console.WriteLine("=== Parol Yenileme ===");

            Console.Write("Ad: ");
            var name = Console.ReadLine()?.Trim();

            Console.Write("Soyad: ");
            var surname = Console.ReadLine()?.Trim();

            Console.Write("Email: ");
            var email = Console.ReadLine()?.Trim().ToLower();

            Console.Write("Telefon: ");
            var phone = Console.ReadLine()?.Trim();

            Console.Write("Password: ");
            var password = Console.ReadLine()?.Trim();

            Console.WriteLine("Rolu seç: 1-Admin, 2-Teacher, 3-Student");
            var roleChoice = Console.ReadLine();

            string roleName = roleChoice switch
            {
                "1" => "Admin",
                "2" => "Teacher",
                "3" => "Student",
                _ => "Student"
            };

            var role = context.Roles.FirstOrDefault(r => r.Name == roleName);
            if (role == null)
            {
                Console.WriteLine("Role tapılmadı!");
                return;
            }

            var user = new User
            {
                Name = name,
                Surname = surname,
                Email = email,
                Phone = phone,
                Password = password,
                RoleId = role.Id
            };
            userService.CreateUser(user);

            if (roleName.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
                teacherService.CreateTeacher(new Teacher { UserId = user.Id, Name = name, Surname = surname });
            else if (roleName.Equals("Student", StringComparison.OrdinalIgnoreCase))
                studentService.CreateStudent(new Student { UserId = user.Id, Name = name, Surname = surname });

            Console.WriteLine($"Qeydiyyat tamamlandı! Rol: {roleName}");
        }
    }
}
