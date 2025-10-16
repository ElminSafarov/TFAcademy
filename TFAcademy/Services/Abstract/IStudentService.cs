using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public interface IStudentService
    {
        public void CreateStudent(Student student);
        public List<Student> GetAllStudent();
        public Student GetStudentById(int id);
        public void DeleteStudent(int id);
        public void UpdateStudent(int studentId, string newName, string newSurname);

        void AssignGroup(int studentId, int groupId);
        void AssignTeacher(int studentId, int teacherId);

    }
}
