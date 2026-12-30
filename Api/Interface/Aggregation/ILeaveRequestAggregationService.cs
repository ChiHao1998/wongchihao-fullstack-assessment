using Api.Model.Contract;
using Api.Model.Contract.Request;

namespace Api.Interface.Aggregation
{
    public interface ILeaveRequestAggregationService
    {
        Task<ResponseWrapper> AggregateAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto);
        Task<ResponseWrapper> AggregateRetrieveLeaveRequestAsync(GetLeaveRequestRequestDto getLeaveRequestQueryDto);
        ResponseWrapper AggregateRetrieveDropDown();
        Task<ResponseWrapper> AggregateRetrieveManagerLeaveRequestAsync(GetManagerLeaveRequestRequestDto getManagerLeaveRequestRequestDto);
        Task<ResponseWrapper> AggregateModifyCancelLeaveRequestAsync(int leaveRequestId);
        Task<ResponseWrapper> AggregateModifyApproveLeaveRequestAsync(int leaveRequestId);
        Task<ResponseWrapper> AggregateModifyRejectLeaveRequestAsync(int leaveRequestId, PutLeaveRequestRejectRequestDto putLeaveRequestRejectRequestDto);
    }
}
