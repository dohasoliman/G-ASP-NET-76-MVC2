using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVC2.Repositories.Classes
{
    public class MemberRepository : GenericRepository<Member> ,IMemberRepository
    {
        private readonly GymDbContext _dbContext;
        public MemberRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
