using System.Net;
using Api.Error;
using Api.Extension;
using Api.Interface.Foundation;
using Api.Interface.Processing;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace Api.Service.Processing
{
    public class EmployeeProcessingService(
        IEmployeeFoundationService iEmployeeFoundationService,
        IPasswordHasherBrokerService iPasswordHasherBrokerService
    ) : IEmployeeProcessingService
    {
        public async Task<Employee> ProcessRetrieveValidateEmployeeCredentialAsync(string email, string password)
        {
            Employee employee = (await iEmployeeFoundationService.RetrieveEmployee(asNoTracking: false)
            .FirstOrDefaultAsync(e => e.Email == email))
            .ValidateEmployeeIsFound(errorMessage: $"Employee with email [{email}] not found.");

            if (!iPasswordHasherBrokerService.Verify(password, employee.PasswordHash))
                throw new ServiceException(message: "Invalid email or password.", HttpStatusCode.BadRequest);

            return employee;
        }

        public async Task<RoleEnum> ProcessRetrieveEmployeeRole(Employee employee)
        => await iEmployeeFoundationService.RetrieveEmployee(asNoTracking: false).AnyAsync(e => e.ManagerId == employee.Id) ?
        RoleEnum.Manager : RoleEnum.Employee;

        public IQueryable<Employee> ProcessRetrieveEmployee(EmployeeFilter? employeeFilter = null, bool asNoTracking = true)
        {
            IQueryable<Employee> employeeQuery = iEmployeeFoundationService.RetrieveEmployee(asNoTracking);

            if (employeeFilter == null) return employeeQuery;

            return employeeQuery
            .WhereIf(employee => employee.ManagerId == employeeFilter.ManagerId, employeeFilter.ManagerId != null);
        }
    }
}
