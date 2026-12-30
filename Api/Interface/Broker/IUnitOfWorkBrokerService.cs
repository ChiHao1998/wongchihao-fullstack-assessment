namespace Api.Interface.Broker
{
    public interface IUnitOfWorkBrokerService
    {
        Task EmployeeLeaveRequestSaveChangesAsync();
    }
}
