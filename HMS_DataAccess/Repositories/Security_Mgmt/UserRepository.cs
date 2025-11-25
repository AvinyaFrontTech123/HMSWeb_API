using HMS_BusinessEntities.Entities.Security_Mgmt;
using HMS_DataAccess.Interfaces;
using HMS_DataAccess.Interfaces.Security_Mgmt;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace HMS_DataAccess.Repositories.Security_Mgmt
{
    public class UserRepository : Repository<User>, IUserRepository
    {
        public UserRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<User?> GetByUserNameAsync(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName)) return null;
            return (await FindAsync(u => u.UserName == userName)).FirstOrDefault();
        }
    }
}
