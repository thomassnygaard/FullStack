using FeedbackSystem.Modules.User.Api;
using FeedbackSystem.Modules.Analytics.Api;
using FeedbackSystem.Modules.Comment.Api;
using FeedbackSystem.Modules.DevOps.Api;
using FeedbackSystem.Modules.Feedback.Api;
using FeedbackSystem.Modules.Image.Api;
using FeedbackSystem.Modules.Notification.Api;
using FeedbackSystem.Modules.Rating.Api;
using FeedbackSystem.Shared.Infrastructure;
using FeedbackSystem.Shared.Infrastructure.Jwt;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddInfrastructure();



// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();


builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Feedback System API", Version = "v1" });
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Please enter a valid token",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type=ReferenceType.SecurityScheme,
                    Id="Bearer"
                }
            },
            new string[]{}
        }
    });
});

// Adds FeedbackSystem Modules to the common Api.
builder.Services.AddCommentModule();
builder.Services.AddDevOpsModule();
builder.Services.AddAnalyticsModule();
builder.Services.AddRatingModule();
builder.Services.AddFeedbackModule();
builder.Services.AddNotificationModule();
builder.Services.AddUserModule();
builder.Services.AddImageModule();

var app = builder.Build();

// Infrastructure
app.UseInfrastructure();

// Use Modules
app.UseDevOpsModule();
app.UseAnalyticsModule();
app.UseCommentModule();
app.UseRatingModule();
app.UseNotificationModule();
app.UseFeedbackModule();
app.UseUserModule();
app.UseImageModule();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();