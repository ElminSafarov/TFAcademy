using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class StudentHandler
    {
        public static void StudentMenu(
            TfaDbContext context,
            Student student,
            ITeacherService teacherService,
            IGroupService groupService)
        {
            Console.Clear();

            while (true)
            {

                student = context.Students
                                 .Include(s => s.Group)
                                 .Include(s => s.Teachers)
                                    .ThenInclude(t => t.Department)
                                 .FirstOrDefault(s => s.Id == student.Id);


                if (student == null)
                {
                    Console.WriteLine("Student tapilmadi!");
                    return;
                }

                Console.WriteLine("\n=== Sagird ===");
                Console.WriteLine("1. Ad ve Soyad yenile");
                Console.WriteLine("2. Oz muellimlerini gor");
                Console.WriteLine("3. Muellim sec");
                Console.WriteLine("4. Qrupu gor");
                Console.WriteLine("5. Qrupu sec");
                Console.WriteLine("6. Cixis");
                Console.Write("Secim: ");
                var choice = Console.ReadLine()?.Trim();

                switch (choice)
                {
                    case "1":
                        Console.Write("Yeni ad: ");
                        var newName = Console.ReadLine()?.Trim();
                        Console.Write("Yeni soyad: ");
                        var newSurname = Console.ReadLine()?.Trim();

                        var user = context.Users.FirstOrDefault(u => u.Id == student.UserId);
                        if (user != null)
                        {
                            if (!string.IsNullOrEmpty(newName)) user.Name = newName;
                            if (!string.IsNullOrEmpty(newSurname)) user.Surname = newSurname;
                            user.UpdatedDate = DateTime.Now;
                        }

                        if (!string.IsNullOrEmpty(newName)) student.Name = newName;
                        if (!string.IsNullOrEmpty(newSurname)) student.Surname = newSurname;
                        student.UpdatedDate = DateTime.Now;

                        context.SaveChanges();
                        Console.WriteLine("Ad ve Soyad yenilendi!");
                        break;

                    case "2":
                        var teachers = context.Teachers
                        .Include(t => t.User)     
                        .Include(t => t.Department)
                        .Where(t => t.Students.Any(s => s.Id == student.Id))
                        .ToList();



                        if (student.Teachers.Count == 0)
                        {
                            Console.WriteLine("Hele muellimlerin yoxdur!");
                        }
                        else
                        {
                            Console.WriteLine("Sizin muellimleriniz:");
                            foreach (var t in teachers)
                            {
                                Console.WriteLine($"{t.User.Name} {t.User.Surname} (Department: {t.Department?.Name ?? "Yox"})");
                            }
                        }
                        break;

                    case "3":
                        Console.WriteLine("Movcud muellimler:");
                        var allTeachers = context.Teachers
                            .Include(t => t.User)       
                            .Include(t => t.Students)   
                            .ToList();

                        foreach (var t in allTeachers)
                            Console.WriteLine($"{t.Id} - {t.User.Name} {t.User.Surname}");

                        Console.Write("Secmek istediyiniz muellimin ID-si: ");
                        if (int.TryParse(Console.ReadLine(), out int teacherId))
                        {
                            var teacher = context.Teachers
                                .Include(t => t.User)
                                .Include(t => t.Students)
                                .FirstOrDefault(t => t.Id == teacherId);

                            if (teacher != null)
                            {
                                if (!teacher.Students.Contains(student))
                                    teacher.Students.Add(student);

                                student.UpdatedDate = DateTime.Now;
                                context.SaveChanges();

                                Console.WriteLine($"Siz {teacher.User.Name} {teacher.User.Surname} muellimine aid oldunuz!");
                            }
                            else
                            {
                                Console.WriteLine("Yanlis ID!");
                            }
                        }
                        break;

                        break;

                    case "4":
                        if (student.Group != null)
                            Console.WriteLine($"Sizin qrupu: {student.Group.Name}");
                        else
                            Console.WriteLine("Hele qrupa aid deyilsiniz!");
                        break;

                    case "5":
                        var groups = context.Groups.ToList();
                        Console.WriteLine("Movcud qruplar:");
                        foreach (var g in groups)
                            Console.WriteLine($"{g.Id} - {g.Name}");

                        Console.Write("Secmek istediyiniz qrupun ID-si: ");
                        if (int.TryParse(Console.ReadLine(), out int groupId))
                        {
                            var group = context.Groups.FirstOrDefault(g => g.Id == groupId);
                            if (group != null)
                            {
                                student.GroupId = group.Id;
                                student.UpdatedDate = DateTime.Now;
                                context.SaveChanges();
                                Console.WriteLine($"Siz {group.Name} qrupuna aid oldunuz!");
                            }
                            else
                                Console.WriteLine("Yanlis ID!");
                        }
                        break;

                    case "6":
                        return;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }
    }
}
