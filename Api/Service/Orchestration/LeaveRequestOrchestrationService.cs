using Api.Interface.Broker;
using Api.Interface.Orchestration;
using Api.Interface.Processing;
using Api.Model.Contract.Request;
using Api.Model.Contract.Response;
using EmployeeLeaveRequestSystem.Api.Extension;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using EmployeeLeaveRequestSystem.Api.Model.Enum;
using Microsoft.EntityFrameworkCore;

namespace Api.Service.Orchestration
{
    public class LeaveRequestOrchestrationService(
        ILeaveRequestProcessingService iLeaveRequestProcessingService,
        IEmployeeProcessingService iEmployeeProcessingService,
        IUnitOfWorkBrokerService iUnitOfWorkBrokerService
    ) : ILeaveRequestOrchestrationService
    {
        public GetLeaveRequestDropDownResponseDto OrchestrateRetrieveDropDown()
       => new()
       {
           LeaveTypeDropDown = EnumExtensions.ToEnumDropDownList<LeaveRequestTypeEnum>()
       };

        public async Task<List<GetLeaveRequestResponseDto>> OrchestrateRetrieveLeaveRequestAsync(GetLeaveRequestRequestDto getLeaveRequestRequestDto)
        {
            IQueryable<LeaveRequest> leaveRequestQuery = iLeaveRequestProcessingService.ProcessRetrieveLeaveRequest(
            new LeaveRequestFilter
            {
                EmployeeId = getLeaveRequestRequestDto.EmployeeId,
                Status = getLeaveRequestRequestDto.Status
            });

            return await leaveRequestQuery
            .Select(leaveRequest => new GetLeaveRequestResponseDto
            {
                Id = leaveRequest.Id,
                Status = leaveRequest.Status.ToString(),
                Type = leaveRequest.Type.ToString(),
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                Reason = leaveRequest.Reason,
                CreatedOn = leaveRequest.CreatedOn,
                UpdatedOn = leaveRequest.UpdatedOn,
                ManagerComment = leaveRequest.ManagerComment
            })
            .ToListAsync();
        }

        public async Task<List<GetManagerLeaveRequestResponseDto>> OrchestrateRetrieveManagerLeaveRequestAsync(GetManagerLeaveRequestRequestDto getManagerLeaveRequestRequestDto)
        {
            IQueryable<Employee> employeeQuery = iEmployeeProcessingService.ProcessRetrieveEmployee(new EmployeeFilter
            {
                ManagerId = getManagerLeaveRequestRequestDto.ManagerId
            });

            IQueryable<LeaveRequest> leaveRequestQuery = iLeaveRequestProcessingService.ProcessRetrieveLeaveRequest(new LeaveRequestFilter
            {
                Status = getManagerLeaveRequestRequestDto.Status
            });

            return await leaveRequestQuery
            .Join(employeeQuery,
            leaveRequest => leaveRequest.EmployeeId,
            employee => employee.Id,
            (leaveRequest, employee) => new GetManagerLeaveRequestResponseDto
            {
                Id = leaveRequest.Id,
                EmployeeEmail = employee.Email,
                Status = leaveRequest.Status.ToString(),
                Type = leaveRequest.Type.ToString(),
                ManagerComment = leaveRequest.ManagerComment,
                CreatedOn = leaveRequest.CreatedOn,
                UpdatedOn = leaveRequest.UpdatedOn,
                StartDate = leaveRequest.StartDate,
                EndDate = leaveRequest.EndDate,
                Reason = leaveRequest.Reason
            }
            ).ToListAsync();
        }

        public async Task OrchestrateAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto)
        {
            await iLeaveRequestProcessingService.ProcessAddLeaveRequestAsync(postLeaveRequestRequestDto);

            await iUnitOfWorkBrokerService.EmployeeLeaveRequestSaveChangesAsync();
        }

        public async Task OrchestrateModifyCancelLeaveRequestAsync(int employeeId, int leaveRequestId)
        {
            await iLeaveRequestProcessingService.ProcessModifyCancelLeaveRequestAsync(employeeId, leaveRequestId);

            await iUnitOfWorkBrokerService.EmployeeLeaveRequestSaveChangesAsync();
        }

        public async Task OrchestrateModifyApproveLeaveRequestAsync(int managerId, int leaveRequestId)
        {
            await iLeaveRequestProcessingService.ProcessModifyApproveLeaveRequestAsync(managerId, leaveRequestId);

            await iUnitOfWorkBrokerService.EmployeeLeaveRequestSaveChangesAsync();
        }

        public async Task OrchestrateModifyRejectLeaveRequestAsync(int managerId, int leaveRequestId, PutLeaveRequestRejectRequestDto putLeaveRequestRejectRequestDto)
        {
            await iLeaveRequestProcessingService.ProcessModifyRejectLeaveRequestAsync(managerId, leaveRequestId, putLeaveRequestRejectRequestDto.Comment);

            await iUnitOfWorkBrokerService.EmployeeLeaveRequestSaveChangesAsync();
        }

    }
}
