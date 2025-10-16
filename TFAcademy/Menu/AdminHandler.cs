using System;
using System.Linq;
using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class AdminHandler
    {

        public static void AdminMenu(
            TfaDbContext context,
            IUserService userService,
            ITeacherService teacherService,
            IStudentService studentService,
            IGroupService groupService,
            IDepartmentService departmentService)
        {
            Console.Clear();
            while (true)
            {
                Console.WriteLine("\n=== Admin Paneli ===");
                Console.WriteLine("1. User-lari goster");
                Console.WriteLine("2. User elave et");
                Console.WriteLine("3. User sil");
                Console.WriteLine("4. User yenile");
                Console.WriteLine("5. Teacher-lari goster");
                Console.WriteLine("6. Student-leri goster");
                Console.WriteLine("7. Qruplari idare et");
                Console.WriteLine("8. Departmentleri idare et");
                Console.WriteLine("9. Teacher-i Departmente elave et");
                Console.WriteLine("10. Student-i Grupa elave et");
                Console.WriteLine("11. Student-i Teacher-e elave et");
                Console.WriteLine("12. Geri");
                Console.Write("Secim: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowUsers(userService);
                        break;
                    case "2":
                        AddUser(context, userService, teacherService, studentService);
                        break;
                    case "3":
                        DeleteUser(userService);
                        break;
                    case "4":
                        UpdateUser(userService);
                        break;
                    case "5":
                        ManageTeachers(teacherService);
                        break;
                    case "6":
                        ManageStudents(studentService);
                        break;
                    case "7":
                        ManageGroups(groupService);
                        break;
                    case "8":
                        ManageDepartments(departmentService);
                        break;
                    case "9":
                        AssignTeacherToDepartment(teacherService, departmentService);
                        break;
                    case "10":
                        AssignStudentToGroup(studentService, groupService);
                        break;
                    case "11":
                        AssignTeacherToStudent(studentService, teacherService);
                        break;
                    case "12":
                        return;
                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }

        private static void ShowUsers(IUserService userService)
        {
            var users = userService.GetAllUser();
            Console.WriteLine("\nID | Name | Surname | Email | RoleId");
            foreach (var u in users)
                Console.WriteLine($"{u.Id} | {u.Name} | {u.Surname} | {u.Email} | {u.RoleId}");
        }

        private static void AddUser(
            TfaDbContext context,
            IUserService userService,
            ITeacherService teacherService,
            IStudentService studentService)
        {
            Console.Write("Ad: "); var name = Console.ReadLine();
            Console.Write("Soyad: "); var surname = Console.ReadLine();
            Console.Write("Email: "); var email = Console.ReadLine()?.Trim().ToLower();
            Console.Write("Telefon: "); var phone = Console.ReadLine()?.Trim();
            Console.Write("Password: "); var password = Console.ReadLine()?.Trim();

            Console.WriteLine("Role sec: 1-Admin, 2-Teacher, 3-Student");
            var roleChoice = Console.ReadLine();
            string roleName = roleChoice switch
            {
                "1" => "Admin",
                "2" => "Teacher",
                "3" => "Student",
                _ => "Student"
            };

            var role = context.Roles.FirstOrDefault(r => r.Name == roleName);
            if (role == null) { Console.WriteLine("Role tapilmadi!"); return; }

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

            if (roleName == "Teacher")
                teacherService.CreateTeacher(new Teacher { UserId = user.Id, Name = name, Surname = surname });
            else if (roleName == "Student")
                studentService.CreateStudent(new Student { UserId = user.Id, Name = name, Surname = surname });

            Console.WriteLine("User elave olundu!");
        }

        private static void DeleteUser(IUserService userService)
        {
            Console.Write("Silinecek User ID-ni daxil edin: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                userService.DeleteUser(id);
                Console.WriteLine("User silindi!");
            }
            else
            {
                Console.WriteLine("Yanlis ID!");
            }
        }

        private static void UpdateUser(IUserService userService)
        {
            Console.Write("Yenilenecek User ID-ni daxil edin: ");
            if (int.TryParse(Console.ReadLine(), out int id))
            {
                var user = userService.GetUserById(id);
                if (user == null) { Console.WriteLine("User tapilmadi!"); return; }

                userService.UpdateUser(user.Id);
                Console.WriteLine("User melumatlari yenilendi!");
            }
            else
            {
                Console.WriteLine("Yanlis ID!");
            }
        }

        private static void ManageTeachers(ITeacherService teacherService)
        {
            var teachers = teacherService.GetAllTeacher();
            Console.WriteLine("\nID | Name | Surname | UserId");
            foreach (var t in teachers)
                Console.WriteLine($"{t.Id} | {t.Name} | {t.Surname} | {t.UserId}");
        }

        private static void ManageStudents(IStudentService studentService)
        {
            var students = studentService.GetAllStudent();
            Console.WriteLine("\nID | Name | Surname | UserId");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} | {s.Name} | {s.Surname} | {s.UserId}");
        }

        private static void AssignTeacherToDepartment(ITeacherService teacherService, IDepartmentService departmentService)
        {
            Console.Write("Teacher ID daxil edin: ");
            int teacherId = int.Parse(Console.ReadLine());
            Console.Write("Department ID daxil edin: ");
            int deptId = int.Parse(Console.ReadLine());

            teacherService.AssignDepartment(teacherId, deptId);
            Console.WriteLine("Teacher department-e elave olundu!");
        }

        private static void AssignStudentToGroup(IStudentService studentService, IGroupService groupService)
        {
            Console.Write("Student ID daxil edin: ");
            int studentId = int.Parse(Console.ReadLine());
            Console.Write("Group ID daxil edin: ");
            int groupId = int.Parse(Console.ReadLine());

            studentService.AssignGroup(studentId, groupId);
            Console.WriteLine("Student grupa elave olundu!");
        }

        private static void AssignTeacherToStudent(IStudentService studentService, ITeacherService teacherService)
        {
            Console.Write("Student ID daxil edin: ");
            int studentId = int.Parse(Console.ReadLine());
            Console.Write("Teacher ID daxil edin: ");
            int teacherId = int.Parse(Console.ReadLine());

            studentService.AssignTeacher(studentId, teacherId);
            Console.WriteLine("Teacher student-ə elave olundu!");
        }



        private static void ManageGroups(IGroupService groupService)
        {
            while (true)
            {
                Console.WriteLine("\n=== Qruplari idarə et ===");
                Console.WriteLine("1. Qruplari goster");
                Console.WriteLine("2. Qrup elave et");
                Console.WriteLine("3. Qrup yenile");
                Console.WriteLine("4. Qrup sil");
                Console.WriteLine("5. Geri");
                Console.Write("Seciminizi edin: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var groups = groupService.GetAllGroup();
                        Console.WriteLine("\nID | Ad");
                        foreach (var g in groups)
                        {
                            Console.WriteLine($"{g.Id} | {g.Name}");
                        }
                        break;
                    case "2":
                        Console.Write("Qrup adi: "); var groupName = Console.ReadLine();
                        groupService.CreateGroup(new Group { Name = groupName });
                        Console.WriteLine("Qrup elave olundu!");
                        break;
                    case "3":
                        Console.Write("Yenilenecek Qrup ID: ");
                        if (int.TryParse(Console.ReadLine(), out int updateId))
                        {
                            var group = groupService.GetGroupById(updateId);
                            if (group != null)
                            {
                                Console.Write($"Yeni Ad ({group.Name}): ");
                                var newName = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newName)) group.Name = newName;
                                groupService.UpdateGroup(group.Id);
                                Console.WriteLine("Qrup yenilendi!");
                            }
                            else
                                Console.WriteLine("Qrup tapilmadi!");
                        }
                        break;
                    case "4":
                        Console.Write("Silinecek Qrup ID: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            groupService.DeleteGroup(deleteId);
                            Console.WriteLine("Qrup silindi!");
                        }
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }

        private static void ManageDepartments(IDepartmentService departmentService)
        {
            while (true)
            {
                Console.WriteLine("\n=== Department-lari idarə et ===");
                Console.WriteLine("1. Department-lari goster");
                Console.WriteLine("2. Department elave et");
                Console.WriteLine("3. Department yenile");
                Console.WriteLine("4. Department sil");
                Console.WriteLine("5. Geri");
                Console.Write("Seciminizi edin: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var departments = departmentService.GetAllDepartment();
                        Console.WriteLine("\nID | Ad");
                        foreach (var d in departments)
                        {
                            Console.WriteLine($"{d.Id} | {d.Name}");
                        }
                        break;
                    case "2":
                        Console.Write("Department adi: "); var depName = Console.ReadLine();
                        departmentService.CreateDepartment(new Department { Name = depName });
                        Console.WriteLine("Department elave olundu!");
                        break;
                    case "3":
                        Console.Write("Yenilenecek Department ID: ");
                        if (int.TryParse(Console.ReadLine(), out int updateId))
                        {
                            var dep = departmentService.GetDepartmentById(updateId);
                            if (dep != null)
                            {
                                Console.Write($"Yeni Ad ({dep.Name}): ");
                                var newName = Console.ReadLine();
                                if (!string.IsNullOrEmpty(newName)) dep.Name = newName;
                                departmentService.UpdateDepartment(dep.Id);
                                Console.WriteLine("Department yenilendi!");
                            }
                            else
                                Console.WriteLine("Department tapilmadi!");
                        }
                        break;
                    case "4":
                        Console.Write("Silinecek Department ID: ");
                        if (int.TryParse(Console.ReadLine(), out int deleteId))
                        {
                            departmentService.DeleteDepartment(deleteId);
                            Console.WriteLine("Department silindi!");
                        }
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }
    }
}
