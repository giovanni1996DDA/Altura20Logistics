using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Security
{
    public interface IAuthService
    {
        Task<string> LoginAsync(string username, string password);
    }
}
