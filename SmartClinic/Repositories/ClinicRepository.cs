using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories;
using SmartClinic.Repository.IRepository;

namespace SmartClinic.Repository
{
    public class ClinicRepository: Repository<Clinic>, IClinicRepository
    {
        private readonly ApplicationDbContext dbContext;

        public ClinicRepository(ApplicationDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
