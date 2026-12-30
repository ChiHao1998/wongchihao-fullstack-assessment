using Api.Interface.Broker;
using Api.Interface.Foundation;
using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace Api.Service.Foundation
{
    public class EmployeeFoundationService(
        IEmployeeLeaveRequestStorageBrokerService iEmployeeLeaveRequestStorageBrokerService
    ) : IEmployeeFoundationService
    {
        public IQueryable<Employee> RetrieveEmployee(bool asNoTracking = true)
        => iEmployeeLeaveRequestStorageBrokerService.SelectEmployee(asNoTracking);
    }
}
