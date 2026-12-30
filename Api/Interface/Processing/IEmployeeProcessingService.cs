using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;

namespace Api.Interface.Processing
{
    public interface IEmployeeProcessingService
    {
        public Task<Employee> ProcessRetrieveValidateEmployeeCredentialAsync(string email, string password);

        public Task<RoleEnum> ProcessRetrieveEmployeeRole(Employee employee);

        IQueryable<Employee> ProcessRetrieveEmployee(EmployeeFilter? employeeFilter = null, bool asNoTracking = true);
    }
}
