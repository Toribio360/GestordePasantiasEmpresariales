using GestordePasantiasEmpresariales.Application.Contracts;
using GestordePasantiasEmpresariales.Application.DTOs.Auth;
using GestordePasantiasEmpresariales.Domain.Entities;
using GestordePasantiasEmpresariales.Domain.Repository;
using Microsoft.AspNetCore.Identity;

namespace GestordePasantiasEmpresariales.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<User?> ValidateCredentialsAsync(
            LoginDto loginDto)
        {
            if (string.IsNullOrWhiteSpace(loginDto.Email) ||
                string.IsNullOrWhiteSpace(loginDto.Password))
            {
                return null;
            }

            var user = await _userRepository.GetByEmailAsync(
                loginDto.Email.Trim().ToLowerInvariant());

            if (user == null || !user.IsActive)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginDto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            if (result ==
                PasswordVerificationResult.SuccessRehashNeeded)
            {
                var newHash = _passwordHasher.HashPassword(
                    user,
                    loginDto.Password);

                user.SetPasswordHash(newHash);

                await _userRepository.UpdateAsync(user);
            }

            return user;
        }
    }
}
