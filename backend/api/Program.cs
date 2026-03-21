using Microsoft.EntityFrameworkCore;
using api.Repositories;
using api.Services;
using api.Exceptions;
using System.Text.Json;
using Api.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<TuduDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<ISubjectRepository, SubjectRepository>();
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", corsBuilder =>
    {
        corsBuilder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowFrontend");

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionHandlerPathFeature =
            context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerPathFeature>();
        var exception = exceptionHandlerPathFeature?.Error;

        var response = context.Response;
        response.ContentType = "application/json";

        var errorResponse = new { message = "Internal server error" };

        if (exception is NotFoundException notFoundEx)
        {
            response.StatusCode = StatusCodes.Status404NotFound;
            errorResponse = new { message = notFoundEx.Message };
        }
        else if (exception is BadRequestException badRequestEx)
        {
            response.StatusCode = StatusCodes.Status400BadRequest;
            errorResponse = new { message = badRequestEx.Message };
        }
        else if (exception is UnauthorizedException unauthorizedEx)
        {
            response.StatusCode = StatusCodes.Status401Unauthorized;
            errorResponse = new { message = unauthorizedEx.Message };
        }
        else
        {
            response.StatusCode = StatusCodes.Status500InternalServerError;
            errorResponse = new { message = "An unexpected error occurred" };
        }

        await response.WriteAsJsonAsync(errorResponse);
    });
});

app.UseAuthorization();
app.MapControllers();
app.Run();