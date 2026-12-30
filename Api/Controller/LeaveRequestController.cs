using Api.Interface.Aggregation;
using Api.Model.Contract;
using Api.Model.Contract.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Api.Controller
{
    [ApiController]
    [Route("api/leave-request")]
    [Produces("application/json")]
    [Authorize]
    public class LeaveRequestController(
        ILeaveRequestAggregationService iLeaveRequestAggregationService
    ) : ControllerBase
    {
        [HttpPost]
        [SwaggerOperation(Summary = "To submit and create leave request")]
        public async Task<IActionResult> PostLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateAddLeaveRequestAsync(postLeaveRequestRequestDto);
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpGet]
        [SwaggerOperation(Summary = "To get employee own leave request with filter on employee id and status")]
        public async Task<IActionResult> GetLeaveRequestAsync([FromQuery] GetLeaveRequestRequestDto getLeaveRequestRequestDto)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateRetrieveLeaveRequestAsync(getLeaveRequestRequestDto);

            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpGet("manager")]
        [Authorize(Roles = "Manager")]
        [SwaggerOperation(Summary = "To get leave requests for manager review and approval")]
        public async Task<IActionResult> GetManagerLeaveRequestAsync([FromQuery] GetManagerLeaveRequestRequestDto getManagerLeaveRequestRequestDto)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateRetrieveManagerLeaveRequestAsync(getManagerLeaveRequestRequestDto);

            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpGet("drop-down")]
        [SwaggerOperation(Summary = "To get drop down for option selection")]
        public IActionResult GetDropDown()
        {
            ResponseWrapper responseWrapper = iLeaveRequestAggregationService.AggregateRetrieveDropDown();
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpPut("cancel/{leaveRequestId}")]
        [SwaggerOperation(Summary = "To cancel leave request")]
        public async Task<IActionResult> PutLeaveRequestCancelAsync(int leaveRequestId)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateModifyCancelLeaveRequestAsync(leaveRequestId);
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpPut("approve/{leaveRequestId}")]
        [Authorize(Roles = "Manager")]
        [SwaggerOperation(Summary = "To approve leave request")]
        public async Task<IActionResult> PutLeaveRequestApproveAsync(int leaveRequestId)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateModifyApproveLeaveRequestAsync(leaveRequestId);
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }

        [HttpPut("reject/{leaveRequestId}")]
        [Authorize(Roles = "Manager")]
        [SwaggerOperation(Summary = "To reject leave request")]
        public async Task<IActionResult> PutLeaveRequestRejectAsync(int leaveRequestId, PutLeaveRequestRejectRequestDto putLeaveRequestRejectRequestDto)
        {
            ResponseWrapper responseWrapper = await iLeaveRequestAggregationService.AggregateModifyRejectLeaveRequestAsync(leaveRequestId, putLeaveRequestRejectRequestDto);
            return StatusCode(responseWrapper.StatusData.StatusCode, responseWrapper);
        }
    }
}
