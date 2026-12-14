using System.Threading.Tasks;

namespace Draw___Guess.Services;

public interface IAuthService
{
    Task<bool> LoginAsync(string user, string pass);
    Task<bool> RegisterAsync(string user, string email, string pass);
    Task SendOtpAsync(string email);
    Task<bool> ResetPasswordAsync(string email, string otp, string newPass);
}
