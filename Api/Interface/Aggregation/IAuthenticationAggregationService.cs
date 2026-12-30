using Api.Model.Contract;
using Api.Model.Contract.Request;

namespace Api.Interface.Aggregation
{
    public interface IAuthenticationAggregationService
    {
        Task<ResponseWrapper> AggregateRetrieveLoginAsync(PostLoginRequestDto postLoginRequestDto);
    }
}
