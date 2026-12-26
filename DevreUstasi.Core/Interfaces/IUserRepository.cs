using DevreUstasi.Core.Models;

namespace DevreUstasi.Core.Interfaces
{
    public interface IUserRepository
    {
        User Register(string username, string password); // Hatalıysa ArgumentException
        User Login(string username, string password);    // Hatalıysa null
        bool Exists(string username);
    }
}