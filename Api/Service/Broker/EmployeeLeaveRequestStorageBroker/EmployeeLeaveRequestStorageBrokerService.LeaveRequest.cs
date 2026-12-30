using Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace EmployeeLeaveRequestSystem.Api.Service.Broker.EmployeeLeaveRequestStorageBroker
{
    public partial class EmployeeLeaveRequestStorageBrokerService : IEmployeeLeaveRequestStorageBrokerService
    {
        public IQueryable<LeaveRequest> SelectLeaveRequest(bool asNoTracking = true)
        => SelectAll<LeaveRequest>(asNoTracking);

        public async Task<LeaveRequest> AddLeaveRequestAsync(LeaveRequest leaveRequest)
        => await InsertAsync(leaveRequest);

        public async Task<LeaveRequest?> SelectLeaveRequest(int id) => await FindAsync<LeaveRequest>(id);

    }
}
