using GestordePasantiasEmpresariales.Application.DTOs.Auth;
using GestordePasantiasEmpresariales.Domain.Entities;

namespace GestordePasantiasEmpresariales.Application.Contracts
{
    public interface IAuthService
    {
        Task<User?> ValidateCredentialsAsync(LoginDto loginDto);
    }
}
