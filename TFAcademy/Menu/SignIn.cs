using Microsoft.EntityFrameworkCore;
using System;
using System.ComponentModel.Design;
using System.Linq;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class SignInHandler
    {

        public static void SignIn(
            TfaDbContext context,
             IUserService userService,
            ITeacherService teacherService,
            IStudentService studentService,
             IDepartmentService departmentService,
             IGroupService groupService)
        {
            Console.Clear();
            Console.WriteLine("=== Giris etmek ===");
            Console.Write("Email: ");
            var emailInput = Console.ReadLine()?.Trim().ToLower();

            Console.Write("Password: ");
            var passwordInput = Console.ReadLine()?.Trim();

            var user = context.Users.Include(u => u.Role)
                .FirstOrDefault(u => u.Email.ToLower() == emailInput);

            if (user == null || user.Password != passwordInput)
            {
                Console.WriteLine("Email və ya şifrə səhvdir!");
                return;
            }

            switch (user.Role.Name)
            {
                case "Admin":
                    AdminHandler.AdminMenu(context, userService, teacherService, studentService,groupService, departmentService);
                    break;

                case "Teacher":
                    var teacher = context.Teachers.FirstOrDefault(t => t.UserId == user.Id);
                    if (teacher != null)
                        TeacherHandler.TeacherMenu(context, teacher, departmentService, studentService);
                    else
                        Console.WriteLine("Teacher məlumatı tapılmadı!");
                    break;

                case "Student":
                    var student = context.Students.FirstOrDefault(s => s.UserId == user.Id);
                    if (student != null)
                        StudentHandler.StudentMenu(context, student, teacherService, groupService);
                    else
                        Console.WriteLine("Student məlumatı tapılmadı!");
                    break;

                default:
                    Console.WriteLine("Role tapılmadı!");
                    break;
            }

        }
    }
}
