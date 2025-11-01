using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;
using SmartClinic.Repository.IRepository;

namespace SmartClinic.Repositories
{
    public class SpecializationRepository : Repository<Specialization>, ISpecializationRepository
    {
        private readonly ApplicationDbContext dbContext;

        public SpecializationRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
