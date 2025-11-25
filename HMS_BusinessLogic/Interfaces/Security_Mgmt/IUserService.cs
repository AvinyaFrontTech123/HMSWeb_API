using HMS_BusinessEntities.Models.Security_Mgmt;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace HMS_BusinessLogic.Interfaces.Security_Mgmt
{
    public interface IUserService
    {
        Task<IEnumerable<UserDto>> GetAllAsync();
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto?> GetByUsernameAsync(string username);
        Task<UserDto> CreateAsync(UserDto dto);
        Task<bool> UpdateAsync(int id, UserDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
