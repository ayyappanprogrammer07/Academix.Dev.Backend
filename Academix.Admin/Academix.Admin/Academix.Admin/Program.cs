using Academix.Admin.Application.interfaceservice;
using Academix.Admin.Application.Services;
using Academix.Admin.infrastructure.interfacerepo;
using Academix.Admin.infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// ✅ Single AddControllers - merged into one
builder.Services.AddControllers(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<loginInterface, LoginService>();
builder.Services.AddScoped<studentmanagementserviceInterface, studentManagementService>();
builder.Services.AddScoped<studentmanagementrepoInterface, studentManagementRepo>();
builder.Services.AddScoped<loginrepoInterface, loginRepos>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
// app.UseHttpsRedirection(); ← comment this out
app.UseAuthorization();
app.MapControllers();
app.Run();