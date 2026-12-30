using Api.Model.Contract.Request;
using Api.Model.Contract.Response;

namespace Api.Interface.Orchestration
{
    public interface IAuthenticationOrchestrationService
    {
        Task<PostLoginResponseDto> OrchestrateRetrieveLoginAsync(PostLoginRequestDto postLoginRequestDto);
    }
}
