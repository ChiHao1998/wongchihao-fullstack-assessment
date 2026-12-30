using Api.Interface.Aggregation;
using Api.Model.Contract;
using Api.Model.Contract.Request;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Controller
{
    [ApiController]
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthenticationController(
        IAuthenticationAggregationService authAggregationService
    ) : ControllerBase
    {
        private readonly IAuthenticationAggregationService _authAggregationService = authAggregationService;

        [HttpPost("login")]
        [SwaggerOperation(Summary = "employee login")]
        public async Task<IActionResult> PostLoginAsync(PostLoginRequestDto postLoginRequestDto)
        {
            ResponseWrapper responseWrapper = await _authAggregationService.AggregateRetrieveLoginAsync(postLoginRequestDto);
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }
    }
}
