using Api.Interface.Broker;
using Api.Interface.Foundation;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;

namespace Api.Service.Foundation
{
    public class LeaveRequestFoundationService(
        IEmployeeLeaveRequestStorageBrokerService iEmployeeLeaveRequestStorageBrokerService
    ) : ILeaveRequestFoundationService
    {
        public async Task<LeaveRequest> AddLeaveRequestAsync(LeaveRequest leaveRequest)
        {
            leaveRequest.Status = LeaveRequestStatusEnum.Pending;
            return await iEmployeeLeaveRequestStorageBrokerService.AddLeaveRequestAsync(leaveRequest);
        }

        public IQueryable<LeaveRequest> RetrieveLeaveRequest(bool asNoTracking = true)
        => iEmployeeLeaveRequestStorageBrokerService.SelectLeaveRequest(asNoTracking);

        public Task<LeaveRequest?> RetrieveLeaveRequest(int id)
        => iEmployeeLeaveRequestStorageBrokerService.SelectLeaveRequest(id);
    }
}
