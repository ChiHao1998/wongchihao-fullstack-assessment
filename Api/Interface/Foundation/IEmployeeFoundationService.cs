using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace Api.Interface.Foundation
{
    public interface IEmployeeFoundationService
    {
        IQueryable<Employee> RetrieveEmployee(bool asNoTracking = true);
    }
}
