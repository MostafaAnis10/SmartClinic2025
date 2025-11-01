using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories;
using SmartClinic.Repository.IRepository;

namespace SmartClinic.Repository
{
    public class DoctorRepository : Repository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext dbContext;

        public DoctorRepository(ApplicationDbContext dbContext) :base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
