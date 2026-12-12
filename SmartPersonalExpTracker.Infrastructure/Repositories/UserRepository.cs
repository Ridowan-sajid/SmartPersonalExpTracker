using SmartPersonalExpTracker.Core.Entities;
using SmartPersonalExpTracker.Core.RepositoryContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartPersonalExpTracker.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        public UserRepository() { 
            
        }
        public async Task<ApplicationUser?> AddUser(ApplicationUser applicationUser)
        {
            throw new NotImplementedException();
        }

        public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
        {
            throw new NotImplementedException();
        }
    }
}
