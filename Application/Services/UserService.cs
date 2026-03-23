using Application.Interfaces;
using Application.Interfaces.Security;
using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class UserService : IUserService
    {
        private readonly IPasswordHasher _passwordHasher;

        public UserService(IPasswordHasher passwordHasher)
        {
            _passwordHasher = passwordHasher;
        }
        public Task<UserDto?> GetByUsernameAsync(string username)
        {
            //Actually, you would retrieve this information from a database. For demonstration purposes, we will hardcode a user.
            var users = new List<UserDto>
            {
                new UserDto
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    Username = "admin",
                    PasswordHash = _passwordHasher.Hash("1234"),
                    Roles = new List<string> { "Admin" }
                }
            };

            var user = users.FirstOrDefault(x => x.Username == username);

            return Task.FromResult(user);
        }
    }
}
