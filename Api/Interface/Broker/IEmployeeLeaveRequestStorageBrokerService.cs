using EmployeeLeaveRequestSystem.Api.Model.Entity;

namespace Api.Interface.Broker
{
    public interface IEmployeeLeaveRequestStorageBrokerService
    {
        IQueryable<Employee> SelectEmployee(bool asNoTracking = true);
        IQueryable<LeaveRequest> SelectLeaveRequest(bool asNoTracking = true);
        Task<LeaveRequest> AddLeaveRequestAsync(LeaveRequest leaveRequest);
        Task<LeaveRequest?> SelectLeaveRequest(int id);
    }
}
