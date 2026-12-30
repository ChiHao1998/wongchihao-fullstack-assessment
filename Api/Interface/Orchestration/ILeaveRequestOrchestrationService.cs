using Api.Model.Contract.Request;
using Api.Model.Contract.Response;

namespace Api.Interface.Orchestration
{
    public interface ILeaveRequestOrchestrationService
    {
        Task OrchestrateAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto);
        GetLeaveRequestDropDownResponseDto OrchestrateRetrieveDropDown();
        Task<List<GetLeaveRequestResponseDto>> OrchestrateRetrieveLeaveRequestAsync(GetLeaveRequestRequestDto getLeaveRequestQueryDto);
        Task<List<GetManagerLeaveRequestResponseDto>> OrchestrateRetrieveManagerLeaveRequestAsync(GetManagerLeaveRequestRequestDto getManagerLeaveRequestRequestDto);
        Task OrchestrateModifyCancelLeaveRequestAsync(int employeeId, int leaveRequestId);
        Task OrchestrateModifyApproveLeaveRequestAsync(int managerId, int leaveRequestId);
        Task OrchestrateModifyRejectLeaveRequestAsync(int managerId, int leaveRequestId, PutLeaveRequestRejectRequestDto putLeaveRequestRejectRequestDto);
    }
}
