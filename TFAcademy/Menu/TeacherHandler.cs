using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Menu
{
    public static class TeacherHandler
    {
        public static void TeacherMenu(TfaDbContext context, Teacher teacher,
                                       IDepartmentService departmentService,
                                       IStudentService studentService)
        {
            Console.Clear();
            while (true)
            {
 

                Console.WriteLine("\n=== Muellim Paneli ===");
                Console.WriteLine("1. Oz telebelerini gor");
                Console.WriteLine("2. Department-i gor");
                Console.WriteLine("3. Cixis");
                Console.Write("Secim: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        var students = context.Students
                            .Include(s => s.Group)
                            .Include(s => s.Teachers)
                            .Where(s => s.Teachers.Any(t => t.Id == teacher.Id))
                            .ToList();

                        if (students.Count == 0)
                            Console.WriteLine("Hele telebeleriniz yoxdur!");
                        else
                        {
                            Console.WriteLine("Sizin telebeleriniz:");
                            foreach (var s in students)
                                Console.WriteLine($"{s.Id} - {s.Name} {s.Surname} (Qrup: {s.Group?.Name ?? "Yox"})");
                        }
                        break;

                    case "2":
                        var teacherWithDept = context.Teachers
                            .Include(t => t.Department)
                            .FirstOrDefault(t => t.Id == teacher.Id);

                        if (teacherWithDept != null && teacherWithDept.Department != null)
                            Console.WriteLine($"Sizin department: {teacherWithDept.Department.Name}");
                        else
                            Console.WriteLine("Hele department-e aid deyilsiniz!");
                        break;

                    case "3":
                        return;

                    default:
                        Console.WriteLine("Yanlis secim!");
                        break;
                }
            }
        }
    }
}
