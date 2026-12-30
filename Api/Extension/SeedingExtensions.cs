using EmployeeLeaveRequestSystem.Api.Context;
using EmployeeLeaveRequestSystem.Api.Service.Broker.PasswordHasherBroker;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace EmployeeLeaveRequestSystem.Api.Extension
{
    public static class SeedingExtensions
    {
        public static async Task SeedEmployeeAsync(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();

            EmployeeLeaveRequestSystemDataContext context = scope.ServiceProvider.GetRequiredService<EmployeeLeaveRequestSystemDataContext>();

            IPasswordHasherBrokerService hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasherBrokerService>();

            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }

            if (context.Employee.Any())
                return;

            Employee manager = new()
            {
                Email = "manager@company.com",
                PasswordHash = hasher.Hash("Manager@123"),
                ManagerId = null,
            };

            manager = (await context.Employee.AddAsync(manager)).Entity;

            await context.SaveChangesAsync();

            await context.Employee.AddAsync(new Employee
            {
                Email = "employee@company.com",
                PasswordHash = hasher.Hash("Employee@123"),
                ManagerId = manager.Id,
            });

            await context.SaveChangesAsync();
        }

        public static async Task SeedLeaveRequestsAsync(this IApplicationBuilder app)
        {
            using IServiceScope scope = app.ApplicationServices.CreateScope();

            EmployeeLeaveRequestSystemDataContext context = scope.ServiceProvider.GetRequiredService<EmployeeLeaveRequestSystemDataContext>();

            if (context.Database.IsRelational())
            {
                await context.Database.MigrateAsync();
            }

            if (context.LeaveRequest.Any())
                return;

            var employee = await context.Employee.FirstAsync(e => e.Email == "employee@company.com");

            var pendingRequest = new LeaveRequest
            {
                EmployeeId = employee.Id,
                StartDate = new DateOnly(2025, 1, 15),
                EndDate = new DateOnly(2025, 1, 19),
                Reason = "Annual leave visit to family",
                Type = Model.Enum.LeaveRequestTypeEnum.Annual,
                Status = Model.Enum.LeaveRequestStatusEnum.Pending,
            };

            var approvedRequest = new LeaveRequest
            {
                EmployeeId = employee.Id,
                StartDate = new DateOnly(2025, 2, 5),
                EndDate = new DateOnly(2025, 2, 9),
                Reason = "Medical checkup",
                Type = Model.Enum.LeaveRequestTypeEnum.Medical,
                Status = Model.Enum.LeaveRequestStatusEnum.Approved,
            };

            var rejectedRequest = new LeaveRequest
            {
                EmployeeId = employee.Id,
                StartDate = new DateOnly(2025, 3, 10),
                EndDate = new DateOnly(2025, 3, 14),
                Reason = "Unpaid family obligations",
                Type = Model.Enum.LeaveRequestTypeEnum.Unpaid,
                Status = Model.Enum.LeaveRequestStatusEnum.Rejected,
            };

            await context.LeaveRequest.AddRangeAsync(pendingRequest, approvedRequest, rejectedRequest);
            await context.SaveChangesAsync();
        }
    }
}
