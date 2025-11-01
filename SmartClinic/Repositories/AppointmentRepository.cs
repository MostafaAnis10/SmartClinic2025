using SmartClinic.Data;
using SmartClinic.Models;
using SmartClinic.Repositories.IRepositories;

namespace SmartClinic.Repositories
{
    public class AppointmentRepository :Repository<Appointment> ,IAppointmentRepository
    {
        private readonly ApplicationDbContext dbContext;

        public AppointmentRepository(ApplicationDbContext dbContext):base(dbContext) 
        {
            this.dbContext = dbContext;
        }
    }
}
