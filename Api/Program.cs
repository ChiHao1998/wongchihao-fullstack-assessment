using EmployeeLeaveRequestSystem.Api.Context;
using EmployeeLeaveRequestSystem.Api.Extension;
using Api.Interface.Broker;
using Api.Service.Foundation;
using Api.Service.Processing;
using Api.Service.Orchestration;
using Api.Service.Aggregation;
using EmployeeLeaveRequestSystem.Api.Interface.Broker;
using EmployeeLeaveRequestSystem.Api.Service.Broker.PasswordHasherBroker;
using Api.Interface.Foundation;
using Api.Interface.Processing;
using Api.Interface.Orchestration;
using EmployeeLeaveRequestSystem.Api.Service.Broker.EmployeeLeaveRequestStorageBroker;
using Api.Interface.Aggregation;
using EmployeeLeaveRequestSystem.Api.Service.Broker.JwtBrokerService;

using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Net;
using System.Text;
using Swashbuckle.AspNetCore.SwaggerUI;
using Api.Model.Contract;
using Api.Model.Builder;
using Api.Service.Broker;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(o => o.AddPolicy("EmployeeLeaveRequestSystem", builder =>
{
    builder
    .AllowAnyOrigin()
    .AllowAnyMethod()
    .AllowAnyHeader()
    .WithExposedHeaders("Content-Disposition");
}));

builder.Services.AddDbContext<EmployeeLeaveRequestSystemDataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")!));

builder.Services.AddScoped<IPasswordHasherBrokerService, PasswordHasherBrokerService>();
builder.Services.AddScoped<IJwtBrokerService, JwtBrokerService>();
builder.Services.AddScoped<IUnitOfWorkBrokerService, UnitOfWorkBrokerService>();
builder.Services.AddScoped<IEmployeeFoundationService, EmployeeFoundationService>();
builder.Services.AddScoped<IEmployeeProcessingService, EmployeeProcessingService>();
builder.Services.AddScoped<IAuthenticationOrchestrationService, AuthenticationOrchestrationService>();
builder.Services.AddScoped<IEmployeeLeaveRequestStorageBrokerService, EmployeeLeaveRequestStorageBrokerService>();
builder.Services.AddScoped<IAuthenticationAggregationService, AuthenticationAggregationService>();
builder.Services.AddScoped<ILeaveRequestAggregationService, LeaveRequestAggregationService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ILeaveRequestOrchestrationService, LeaveRequestOrchestrationService>();
builder.Services.AddScoped<ILeaveRequestProcessingService, LeaveRequestProcessingService>();
builder.Services.AddScoped<ILeaveRequestFoundationService, LeaveRequestFoundationService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddControllers()
.ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        string errorMessage = context.ModelState
            .SelectMany(ms => ms.Value?.Errors ?? [])
            .Select(e => e.ErrorMessage)
            .FirstOrDefault() ?? "Validation failed.";

        return new BadRequestObjectResult(
            new ResponseWrapperBuilder()
                .FailWithStatus(400, errorMessage)
                .Build()
        );
    };
})
.AddJsonOptions(options =>
{
    options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    options.JsonSerializerOptions.PropertyNamingPolicy = null;
});

builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
}); ;

builder.Services.AddAuthentication(x =>
{
    x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.RequireHttpsMetadata = false;
    options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes("this-is-a-very-secret-key-at-least-32-characters!")),
        ValidateIssuer = false,
        ValidateAudience = false
    };

    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            ResponseWrapper responseWrapper = new ResponseWrapperBuilder()
                .FailWithStatus(401, "Authentication failed. Please provide a valid token.")
                .Build();

            await HttpResponseWriter.WriteResponseWrapperToHttpResponseAsync(context.Response, responseWrapper, HttpStatusCode.Unauthorized);
        },

        OnForbidden = async context =>
        {
            ResponseWrapper responseWrapper = new ResponseWrapperBuilder()
                .FailWithStatus(403, "Forbidden access. This user is not allowed to access this resource.")
                .Build();

            await HttpResponseWriter.WriteResponseWrapperToHttpResponseAsync(context.Response, responseWrapper, HttpStatusCode.Forbidden);
        }
    };
});

builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Employee Leave Request System Api V1",
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] { }
        }
    });
});

var app = builder.Build();

app.UseCors("EmployeeLeaveRequestSystem");

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(config =>
    {
        config.DocumentTitle = "employee leave request system";
        config.RoutePrefix = "swagger";
        config.DocExpansion(DocExpansion.None);
    });
}

app.UseAuthentication();
app.UseAuthorization();

app.UseHttpsRedirection();

await app.SeedEmployeeAsync();
await app.SeedLeaveRequestsAsync();

app.MapControllers();

app.Run();

public partial class Program { }
