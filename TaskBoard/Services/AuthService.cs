using TaskBoard.Data;
using TaskBoard.Models;

namespace TaskBoard.Services
{
    public interface IAuthService
    {
        User Authenticate(string username, string password);
    }

    public class AuthService : IAuthService
    {
        private readonly DbAccess _dbAccess;
        public AuthService(DbAccess dbAccess)
        {
            _dbAccess = dbAccess;
        }

        public User Authenticate(string username, string password)
        {
            try
            {
                User? result = _dbAccess.GetResultSingle<User>("sp_auth", username, password);
                return result;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
    }
}
