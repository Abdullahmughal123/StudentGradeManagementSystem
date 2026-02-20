using Microsoft.EntityFrameworkCore;
using StudentGradeManagementApi.Data;
using StudentGradeManagementApi.Services;

var builder = WebApplication.CreateBuilder(args);

#region Database Configuration

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")
    )
);

#endregion

#region Dependency Injection

builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddScoped<ISubjectService, SubjectService>();
builder.Services.AddScoped<IGradeService, GradeService>();

#endregion

#region Controllers & JSON Settings

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Enums will be shown as string in Swagger & API responses
        options.JsonSerializerOptions.Converters.Add(
            new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

#endregion

var app = builder.Build();

#region Middleware Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();