using HMS_DataAccess.Interfaces.Security_Mgmt;
using System;
using System.Collections.Generic;
using System.Text;

namespace HMS_DataAccess.UOW
{
    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        Task<int> CompleteAsync();
    }
}
