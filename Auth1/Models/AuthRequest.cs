using AuthApi.Models;

namespace AuthApi.Models
{
    public record AuthRequest(string UserName, string Password);
}