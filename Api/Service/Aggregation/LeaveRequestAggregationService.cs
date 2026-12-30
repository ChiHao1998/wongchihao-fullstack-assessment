using Api.Error;
using Api.Interface.Aggregation;
using Api.Interface.Orchestration;
using Api.Model.Builder;
using Api.Model.Contract;
using Api.Model.Contract.Request;
using Api.Model.Contract.Response;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;

namespace Api.Service.Aggregation
{
    public class LeaveRequestAggregationService(
        ILeaveRequestOrchestrationService iLeaveRequestOrchestrationService,
        IJwtBrokerService jwtBrokerService
    ) : ILeaveRequestAggregationService
    {
        public async Task<ResponseWrapper> AggregateAddLeaveRequestAsync(PostLeaveRequestRequestDto postLeaveRequestRequestDto)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();
                postLeaveRequestRequestDto.EmployeeId = tokenPayload.EmployeeId;

                await iLeaveRequestOrchestrationService.OrchestrateAddLeaveRequestAsync(postLeaveRequestRequestDto);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Leave request created successfully.")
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

        public async Task<ResponseWrapper> AggregateModifyCancelLeaveRequestAsync(int leaveRequestId)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();

                await iLeaveRequestOrchestrationService.OrchestrateModifyCancelLeaveRequestAsync(tokenPayload.EmployeeId, leaveRequestId);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Leave request cancelled.")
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

        public async Task<ResponseWrapper> AggregateModifyApproveLeaveRequestAsync(int leaveRequestId)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();

                await iLeaveRequestOrchestrationService.OrchestrateModifyApproveLeaveRequestAsync(tokenPayload.EmployeeId, leaveRequestId);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Leave request approved.")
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

        public async Task<ResponseWrapper> AggregateModifyRejectLeaveRequestAsync(int leaveRequestId, PutLeaveRequestRejectRequestDto putLeaveRequestRejectRequestDto)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();

                await iLeaveRequestOrchestrationService.OrchestrateModifyRejectLeaveRequestAsync(tokenPayload.EmployeeId, leaveRequestId, putLeaveRequestRejectRequestDto);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Leave request rejected.")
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

        public async Task<ResponseWrapper> AggregateRetrieveLeaveRequestAsync(GetLeaveRequestRequestDto getLeaveRequestRequestDto)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();
                getLeaveRequestRequestDto.EmployeeId = tokenPayload.EmployeeId;

                List<GetLeaveRequestResponseDto> getLeaveRequestResponseDtoList = await iLeaveRequestOrchestrationService.OrchestrateRetrieveLeaveRequestAsync(getLeaveRequestRequestDto);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Leave request retrieved successfully")
                .WithData(getLeaveRequestResponseDtoList)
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

        public async Task<ResponseWrapper> AggregateRetrieveManagerLeaveRequestAsync(GetManagerLeaveRequestRequestDto getManagerLeaveRequestRequestDto)
        {
            try
            {
                TokenPayload tokenPayload = jwtBrokerService.GetPayloadFromHttpContext();
                getManagerLeaveRequestRequestDto.ManagerId = tokenPayload.EmployeeId;

                List<GetManagerLeaveRequestResponseDto> getManagerLeaveRequestResponseDtoList = await iLeaveRequestOrchestrationService.OrchestrateRetrieveManagerLeaveRequestAsync(getManagerLeaveRequestRequestDto);

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Manager leave request retrieved successfully")
                .WithData(getManagerLeaveRequestResponseDtoList)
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
        public ResponseWrapper AggregateRetrieveDropDown()
        {
            try
            {
                GetLeaveRequestDropDownResponseDto getLeaveRequestDropDownResponseDto = iLeaveRequestOrchestrationService.OrchestrateRetrieveDropDown();

                return new ResponseWrapperBuilder()
                .SuccessWithStatus(statusCode: StatusCodes.Status200OK, statusMessage: $"Drop down retrieved successfully")
                .WithData(getLeaveRequestDropDownResponseDto)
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
