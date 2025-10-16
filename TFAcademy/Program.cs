using TFAcademy.context;
using TFAcademy.Menu;
using TFAcademy.Services.Abstract;
using TFAcademy.Services.Concrete;

class Program
{
    static void Main(string[] args)
    {
        using var context = new TfaDbContext();

        IDepartmentService departmentService = new DepartmentService(context);
        IGroupService groupService = new GroupService(context);
        IRoleService roleService = new RoleService(context);
        IUserService userService = new UserService(context);
        ITeacherService teacherService = new TeacherService(context);
        IStudentService studentService = new StudentService(context);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n==== Texniki Fenler Akademiyasi ====");
            Console.WriteLine("1. Qeydiyyat");
            Console.WriteLine("2. Giris");
            Console.WriteLine("3. Parolu unutdum");
            Console.WriteLine("4. Cixmaq");
            Console.Write("Seçim: ");
            var choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    SignUpHandler.SignUp(context, userService, teacherService, studentService);


                    break;

                case "2":
                    SignInHandler.SignIn(context, userService, teacherService, studentService, departmentService, groupService);

                    break;

                case "3":
                    ForgotPasswordHandler.Execute(userService);
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Yanlış seçim!");
                    break;
            }

        }


    }
}
