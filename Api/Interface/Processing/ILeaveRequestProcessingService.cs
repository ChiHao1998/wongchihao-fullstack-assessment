using Api.Model.Contract.Request;
using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace Api.Interface.Processing
{
    public interface ILeaveRequestProcessingService
    {
        Task<LeaveRequest> ProcessAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto);
        IQueryable<LeaveRequest> ProcessRetrieveLeaveRequest(LeaveRequestFilter? leaveRequestFilter = null, bool asNoTracking = true);
        Task<LeaveRequest> ProcessModifyCancelLeaveRequestAsync(int employeeId, int leaveRequestId);
        Task<LeaveRequest> ProcessModifyApproveLeaveRequestAsync(int managerId, int leaveRequestId);
        Task<LeaveRequest> ProcessModifyRejectLeaveRequestAsync(int managerId, int leaveRequestId, string comment);
    }
}
