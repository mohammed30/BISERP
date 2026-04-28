using BIS_ERP.Modules.Identity.Domain;
using System;
using System.Threading.Tasks;

namespace BIS_ERP.Modules.Identity.Application.Interfaces;

public interface IIdentityService
{
    Task<(bool Succeeded, string UserId)> RegisterUserAsync(string email, string password, string fullName);
    Task<(bool Succeeded, string Token, string RefreshToken)> LoginAsync(string email, string password);
    Task<bool> AddUserToRoleAsync(string userId, string roleName);
    Task<bool> CreateRoleAsync(string roleName, string description);
}
