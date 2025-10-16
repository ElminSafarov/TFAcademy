using Microsoft.EntityFrameworkCore;
using TFAcademy.context;
using TFAcademy.Entites;
using TFAcademy.Helper;
using TFAcademy.Services.Abstract;

namespace TFAcademy.Services.Concrete
{
    public class UserService : IUserService
    {
        TfaDbContext _context;
        public Dictionary<int, string> otpStorage { get; } = new();

        public UserService(TfaDbContext context)
        {
            _context = context;
        }

        public void CreateUser(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) ||
                                      string.IsNullOrWhiteSpace(user.Surname) ||
                                      string.IsNullOrWhiteSpace(user.Email) ||
                                      string.IsNullOrWhiteSpace(user.Phone) ||
                                      string.IsNullOrWhiteSpace(user.Password))
            {
                throw new Exception("Butun required saheler doldurulmalidir!");
            }

            var role = _context.Roles.Find(user.RoleId);
            if (role == null)
                throw new Exception("Daxil edilen RoleId movcud deyil!");


            string otp = EmailHelper.SendVerificationCode(user.Email);
            if (otp == null)
            {
                throw new Exception("Email gonderile bilmedi, user elava olunmadı.");
            }

            Console.WriteLine("Email-e OTP gonderildi. Zehmet olmasa daxil edin:");
            string enteredOtp = Console.ReadLine();


            if (enteredOtp != otp)
            {
                Console.WriteLine("Daxil edilen OTP sehvdir! User elave olunmadi.");
                return; 
            }

            _context.Users.Add(user);
            _context.SaveChanges();

            if (role.Name == "Teacher")
            {
                var teacher = new Teacher
                {
                    UserId = user.Id,
                    Name = user.Name,
                    Surname = user.Surname,

                };
                _context.Teachers.Add(teacher);
            }
            else if (role.Name == "Student")
            {
                var student = new Student
                {
                    UserId = user.Id,
                    Name = user.Name,
                    Surname = user.Surname,

                };
                _context.Students.Add(student);
            }

            _context.SaveChanges();
        }

        public List<User> GetAllUser()
        {
            return _context.Users
                             .Include(u => u.Role)
                             .Where(u => !u.IsDeleted)
                             .ToList();
        }

        public User GetUserById(int id)
        {
            return _context.Users
                  .Include(u => u.Role)
                  .FirstOrDefault(u => u.Id == id && !u.IsDeleted);
        }

        public void DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null)
            {
                user.IsDeleted = true;
                user.DeletedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void UpdateUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null && !user.IsDeleted)
            {
                Console.Write("Yeni ad daxil edin: ");
                string newName = Console.ReadLine();

                user.Name = newName;
                user.UpdatedDate = DateTime.Now;
                _context.SaveChanges();
            }
        }

        public void SendPasswordResetOtp(string email)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null)
                throw new Exception("Bele email tapilmadi!");

            string otp = EmailHelper.SendVerificationCode(email);
            if (otp == null)
                throw new Exception("OTP gondərile bilmedi!");

            otpStorage[user.Id] = otp;
            Console.WriteLine("Email-e OTP gönderildi.");
        }

        public void ResetPassword(string email, string enteredOtp, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Email == email && !u.IsDeleted);
            if (user == null)
                throw new Exception("Bele email tapilmadi!");

            if (!otpStorage.ContainsKey(user.Id))
                throw new Exception("OTP tapilmadi. Yeniden gonderin.");

            if (otpStorage[user.Id] != enteredOtp)
                throw new Exception("Duzgun OTP daxil edilmeyib.");

            user.Password = newPassword;
            user.UpdatedDate = DateTime.Now;

            _context.SaveChanges();
            otpStorage.Remove(user.Id);

        }
    }
}
