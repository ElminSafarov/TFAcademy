using TFAcademy.Entites;

namespace TFAcademy.Services.Abstract
{
    public interface IUserService
    {
        public void CreateUser(User user);
        public List<User> GetAllUser();
        public User GetUserById(int id);
        public void DeleteUser(int id);
        public void UpdateUser(int id);


        void SendPasswordResetOtp(string email);
        void ResetPassword(string email, string enteredOtp, string newPassword);

    }
}
