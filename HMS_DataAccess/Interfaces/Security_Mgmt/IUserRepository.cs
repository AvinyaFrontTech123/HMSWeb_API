using HMS_BusinessEntities.Entities.Security_Mgmt;
using System.Threading.Tasks;

namespace HMS_DataAccess.Interfaces.Security_Mgmt
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByUserNameAsync(string userName);
    }
}
