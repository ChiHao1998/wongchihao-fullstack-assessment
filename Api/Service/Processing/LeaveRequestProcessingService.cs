using System.Net;
using Api.Error;
using Api.Extension;
using Api.Interface.Foundation;
using Api.Interface.Processing;
using Api.Model.Contract.Request;
using EmployeeLeaveRequestSystem.Api.Extension;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace Api.Service.Processing
{
    public class LeaveRequestProcessingService(
        ILeaveRequestFoundationService iLeaveRequestFoundationService,
        IEmployeeFoundationService iEmployeeFoundationService
    ) : ILeaveRequestProcessingService
    {
        public async Task<LeaveRequest> ProcessAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto)
        {
            Employee employee = (await iEmployeeFoundationService.RetrieveEmployee(asNoTracking: false)
            .FirstOrDefaultAsync(employee => employee.Id == postLeaveRequestRequestDto.EmployeeId))
            .ValidateEmployeeIsFound(errorMessage: $"Employee [{postLeaveRequestRequestDto.EmployeeId}] not found");

            if (postLeaveRequestRequestDto.StartDate > postLeaveRequestRequestDto.EndDate)
                throw new ServiceException(message: $"Start date must be before end date", HttpStatusCode.BadRequest);

            if (postLeaveRequestRequestDto.Reason.Length < 10)
                throw new ServiceException(message: "Reason must be at least 10 characters", HttpStatusCode.BadRequest);

            if (!Enum.IsDefined(typeof(LeaveRequestTypeEnum), postLeaveRequestRequestDto.Type))
                throw new ServiceException(message: $"Invalid leave request type. Available options: {string.Join(", ", EnumExtensions.GetOptionList<LeaveRequestTypeEnum>())}", HttpStatusCode.BadRequest);

            LeaveRequest? overlappedLeaveRequest = await iLeaveRequestFoundationService.RetrieveLeaveRequest(asNoTracking: false)
            .Where(leaveRequest => leaveRequest.EmployeeId == employee.Id)
            .Where(leaveRequest => leaveRequest.Status == LeaveRequestStatusEnum.Pending || leaveRequest.Status == LeaveRequestStatusEnum.Approved)
            .Where(leaveRequest => leaveRequest.StartDate <= postLeaveRequestRequestDto.EndDate)
            .Where(leaveRequest => postLeaveRequestRequestDto.StartDate <= leaveRequest.EndDate)
            .FirstOrDefaultAsync();

            if (overlappedLeaveRequest != null)
                throw new ServiceException(message: $"Overlapped [{overlappedLeaveRequest.Status}] leave request found from [{overlappedLeaveRequest.StartDate}] to [{overlappedLeaveRequest.EndDate}]", HttpStatusCode.BadRequest);

            return await iLeaveRequestFoundationService.AddLeaveRequestAsync(new LeaveRequest
            {
                EmployeeId = employee.Id,
                StartDate = postLeaveRequestRequestDto.StartDate,
                EndDate = postLeaveRequestRequestDto.EndDate,
                Type = postLeaveRequestRequestDto.Type,
                Reason = postLeaveRequestRequestDto.Reason
            });
        }

        public IQueryable<LeaveRequest> ProcessRetrieveLeaveRequest(LeaveRequestFilter? leaveRequestFilter = null, bool asNoTracking = true)
        {
            IQueryable<LeaveRequest> leaveRequestQuery = iLeaveRequestFoundationService.RetrieveLeaveRequest(asNoTracking);

            if (leaveRequestFilter == null) return leaveRequestQuery;

            return leaveRequestQuery
            .WhereIf(leaveRequest => leaveRequest.EmployeeId == leaveRequestFilter.EmployeeId, leaveRequestFilter.EmployeeId != null)
            .WhereIf(leaveRequest => leaveRequest.Status == leaveRequestFilter.Status, leaveRequestFilter.Status != null);
        }

        public async Task<LeaveRequest> ProcessModifyCancelLeaveRequestAsync(int employeeId, int leaveRequestId)
        {
            LeaveRequest leaveRequest = (await iLeaveRequestFoundationService.RetrieveLeaveRequest(leaveRequestId))
            .ValidateLeaveRequestIsFound(errorMessage: $"Leave request with id [{leaveRequestId}] not found.");

            leaveRequest.ValidateLeaveRequestEmployeeIdMatch(employeeId);

            leaveRequest.ValidateLeaveRequestStatusIsPending(errorMessage: $"Unable to cancel due to leave request is already in [{leaveRequest.Status}] status");

            return leaveRequest.Cancel();
        }

        public async Task<LeaveRequest> ProcessModifyApproveLeaveRequestAsync(int managerId, int leaveRequestId)
        {
            LeaveRequest leaveRequest = (await iLeaveRequestFoundationService.RetrieveLeaveRequest(asNoTracking: false)
            .Include(leaveRequest => leaveRequest.Employee)
            .FirstOrDefaultAsync(leaveRequest => leaveRequest.Id == leaveRequestId))
            .ValidateLeaveRequestIsFound(errorMessage: $"Leave request with id [{leaveRequestId}] not found.");

            leaveRequest.RetrieveEmployee().ValidateEmployeeManagerIdMatch(managerId);

            leaveRequest.ValidateLeaveRequestStatusIsPending(errorMessage: $"Unable to approve due to leave request is already in [{leaveRequest.Status}] status");

            return leaveRequest.Approve();
        }

        public async Task<LeaveRequest> ProcessModifyRejectLeaveRequestAsync(int managerId, int leaveRequestId, string comment)
        {
            LeaveRequest leaveRequest = (await iLeaveRequestFoundationService.RetrieveLeaveRequest(asNoTracking: false)
            .Include(leaveRequest => leaveRequest.Employee)
            .FirstOrDefaultAsync(leaveRequest => leaveRequest.Id == leaveRequestId))
            .ValidateLeaveRequestIsFound(errorMessage: $"Leave request with id [{leaveRequestId}] not found.");

            leaveRequest.RetrieveEmployee().ValidateEmployeeManagerIdMatch(managerId);

            leaveRequest.ValidateLeaveRequestStatusIsPending(errorMessage: $"Unable to reject due to leave request is already in [{leaveRequest.Status}] status");

            return leaveRequest.Reject(comment);
        }
    }
}
