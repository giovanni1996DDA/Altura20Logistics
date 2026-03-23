using Application.Interfaces;
using Application.Interfaces.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.UseCases.Auth
{
    public class AuthService : IAuthService
    {
        private readonly IUserService _usuarioService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IJwtGenerator _jwtGenerator;

        public AuthService( IUserService usuarioService, IPasswordHasher passwordHasher, IJwtGenerator jwtGenerator)
        {
            _usuarioService = usuarioService;
            _passwordHasher = passwordHasher;
            _jwtGenerator = jwtGenerator;
        }

        public async Task<string> LoginAsync(string username, string password)
        {
            var user = await _usuarioService.GetByUsernameAsync(username);

            if (user is null)
                throw new Exception("Usuario o contraseña inválidos.");

            if (!_passwordHasher.Verify(password, user.PasswordHash))
                throw new Exception("Usuario o contraseña inválidos.");

            return _jwtGenerator.GenerateToken(user);
        }
    }
}
