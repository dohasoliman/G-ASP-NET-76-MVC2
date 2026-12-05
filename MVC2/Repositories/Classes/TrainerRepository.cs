using MVC2.Contexts;
using MVC2.Entities;
using MVC2.Repositories.Interfaces;

namespace MVC2.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDbContext _dbContext;

        public TrainerRepository(GymDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }
    }
}
