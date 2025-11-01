using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;

namespace SmartClinic.Repositories
{
    public class PatientRepository :Repository<Patient> ,IPatientRepository
    {
        private readonly ApplicationDbContext dbContext;

        public PatientRepository(ApplicationDbContext dbContext):base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
