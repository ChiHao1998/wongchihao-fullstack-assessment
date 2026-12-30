using EmployeeLeaveRequestSystem.Api.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveRequestSystem.Api.Context
{
    public class EmployeeLeaveRequestSystemDataContext(DbContextOptions<EmployeeLeaveRequestSystemDataContext> options) : DbContext(options)
    {
        public DbSet<Employee> Employee => Set<Employee>();
        public DbSet<LeaveRequest> LeaveRequest => Set<LeaveRequest>();
    }
}
