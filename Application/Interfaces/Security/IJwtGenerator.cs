using Application.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces.Security
{
    public interface IJwtGenerator
    {
        string GenerateToken(UserDto user);
    }
}
