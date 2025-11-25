using HMS_BusinessEntities.Models.Security_Mgmt;
using System;
using System.Collections.Generic;
using System.Text;

namespace HMS_BusinessLogic.Interfaces
{
    public interface IAuthService
    {
        Task<string?> LoginAsync(UserDto request);
    }
}
