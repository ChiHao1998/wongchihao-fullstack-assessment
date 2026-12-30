using Api.Error;
using Api.Interface.Aggregation;
using Api.Interface.Orchestration;
using Api.Model.Builder;
using Api.Model.Contract;
using Api.Model.Contract.Request;
using Api.Model.Contract.Response;

namespace Api.Service.Aggregation
{
    public class AuthenticationAggregationService(
        IAuthenticationOrchestrationService iAuthenticationOrchestrationService
    ) : IAuthenticationAggregationService
    {
        public async Task<ResponseWrapper> AggregateRetrieveLoginAsync(PostLoginRequestDto postLoginRequestDto)
        {
            try
            {
                PostLoginResponseDto loginResponse = await iAuthenticationOrchestrationService.OrchestrateRetrieveLoginAsync(postLoginRequestDto);

                return new ResponseWrapperBuilder()
                    .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Login successful")
                    .WithData(loginResponse)
                    .Build();
            }
            catch (ServiceException serviceException)
            {
                return new ResponseWrapperBuilder()
                    .FailWithStatus(serviceException.GetStatusCodeNumber(), serviceException.Message)
                    .Build();
            }
            catch
            {
                return new ResponseWrapperBuilder()
                    .FailWithStatus(statusCode: StatusCodes.Status500InternalServerError, statusMessage: "Something's wrong")
                    .Build();
            }
        }
    }
}
