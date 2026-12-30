using Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace EmployeeLeaveRequestSystem.Api.Service.Broker.EmployeeLeaveRequestStorageBroker
{
    public partial class EmployeeLeaveRequestStorageBrokerService : IEmployeeLeaveRequestStorageBrokerService
    {
        public IQueryable<Employee> SelectEmployee(bool asNoTracking = true)
        => SelectAll<Employee>(asNoTracking);
    }
}
