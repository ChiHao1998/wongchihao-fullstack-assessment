using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace Api.Interface.Foundation
{
    public interface ILeaveRequestFoundationService
    {
        IQueryable<LeaveRequest> RetrieveLeaveRequest(bool asNoTracking = true);
        Task<LeaveRequest?> RetrieveLeaveRequest(int id);
        Task<LeaveRequest> AddLeaveRequestAsync(LeaveRequest leaveRequest);
    }
}
