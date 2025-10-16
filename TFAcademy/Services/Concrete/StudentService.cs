using Microsoft.EntityFrameworkCore;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Services.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;

namespace TFAcademy.Services.Concrete
{
    public class StudentService : IStudentService
    {
        private readonly TfaDbContext _context;

        public StudentService(TfaDbContext context)
        {
            _context = context;
        }

        public void AssignGroup(int studentId, int groupId)
        {
            var student = _context.Students.Find(studentId);
            if (student == null) throw new Exception("Student tapilmadi!");

            student.GroupId = groupId;
            _context.SaveChanges();
        }

        public void AssignTeacher(int studentId, int teacherId)
        {
            var student = _context.Students
                                   .Include(s => s.Teachers)
                                   .FirstOrDefault(s => s.Id == studentId);
            if (student == null)
                throw new Exception("Student tapilmadi!");

            var teacher = _context.Teachers
                                  .FirstOrDefault(t => t.Id == teacherId);
            if (teacher == null)
                throw new Exception("Teacher tapilmadi!");

            if (!student.Teachers.Any(t => t.Id == teacher.Id))
            {
                student.Teachers.Add(teacher);
                _context.SaveChanges();
            }
        }

        public void CreateStudent(Student student)
        {
            _context.Students.Add(student);
            _context.SaveChanges();
        }

        public void DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                student.IsDeleted = true;
                student.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public List<Student> GetAllStudent()
        {
            return _context.Students.Where(c => !c.IsDeleted).ToList();
        }

        public Student GetStudentById(int id)
        {
            return _context.Students
                           .Include(s => s.User) 
                           .FirstOrDefault(s => s.Id == id);
        }

        public void UpdateStudent(int studentId, string newName, string newSurname)
        {
            var student = _context.Students
                .Include(s => s.User)
                .FirstOrDefault(s => s.Id == studentId);

            if (student != null)
            {
                if (!string.IsNullOrEmpty(newName))
                {
                    student.Name = newName;
                    student.User.Name = newName;
                }

                if (!string.IsNullOrEmpty(newSurname))
                {
                    student.Surname = newSurname;
                    student.User.Surname = newSurname;
                }

                student.UpdatedDate = DateTime.Now;
                student.User.UpdatedDate = DateTime.Now;

                _context.SaveChanges();
            }
            else
            {
                throw new Exception("Student tapilmadi!");
            }
        }
    }
}
