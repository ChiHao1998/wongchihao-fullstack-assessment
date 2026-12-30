using Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Context;

namespace Api.Service.Broker
{
    public class UnitOfWorkBrokerService(
        EmployeeLeaveRequestSystemDataContext employeeLeaveRequestSystemDataContext
    ) : IUnitOfWorkBrokerService
    {
        public async Task EmployeeLeaveRequestSaveChangesAsync() => await employeeLeaveRequestSystemDataContext.SaveChangesAsync();
    }
}
