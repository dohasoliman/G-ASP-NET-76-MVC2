using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;

namespace MVC2.Repositories.Classes
{
    public class PlanRepository : GenericRepository<Plan>, IPlanRepository
    {
        private readonly GymDbContext _dbContext;
        public PlanRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
        
    }
}
