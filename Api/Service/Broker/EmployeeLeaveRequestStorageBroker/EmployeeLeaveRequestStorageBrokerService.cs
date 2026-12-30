using Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Context;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveRequestSystem.Api.Service.Broker.EmployeeLeaveRequestStorageBroker
{
    public partial class EmployeeLeaveRequestStorageBrokerService(
        EmployeeLeaveRequestSystemDataContext employeeLeaveRequestSystemDataContext
    ) : IEmployeeLeaveRequestStorageBrokerService
    {
        private IQueryable<TEntity> SelectAll<TEntity>(bool asNoTracking = true) where TEntity : class
        => asNoTracking ?
        employeeLeaveRequestSystemDataContext.Set<TEntity>().AsNoTracking() :
        employeeLeaveRequestSystemDataContext.Set<TEntity>().AsTracking();

        private async Task<TEntity> InsertAsync<TEntity>(TEntity entity) where TEntity : class
        {
            DbSet<TEntity> dbSet = employeeLeaveRequestSystemDataContext.Set<TEntity>();
            await dbSet.AddAsync(entity);
            return entity;
        }

        private async Task<TEntity?> FindAsync<TEntity>(params object?[]? keyValues) where TEntity : class => await employeeLeaveRequestSystemDataContext.Set<TEntity>().FindAsync(keyValues);
    }
}
