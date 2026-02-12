using SearchEmpleados_Application;
using SearchEmpleados_Infraestructure;
using SearchEmpleados_TestLenoxHr.Properties.Resources;
using SharpGrip.FluentValidation.AutoValidation.Mvc.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

#region Application dependencies
// Add Application dependencies
builder.Services.AddApplication();
// Add FluentValidations
builder.Services.AddFluentValidationAutoValidation();
#endregion

#region Database / Infraestructure dependencies
var serverName = Environment.GetEnvironmentVariable(Configuration.DB_SERVER_NAME) ?? Configuration.DB_SERVER_NAME_DEFAULT;

var connectionStringTemp = builder.Configuration.GetConnectionString(Configuration.DB_CONNECTIONSTRING);

if (string.IsNullOrWhiteSpace(connectionStringTemp))
    throw new ArgumentException(ExceptionsMessages.Exception_ConnectionString_Empty);

// Replace connectionString server name
var connectionString = connectionStringTemp.Replace(Configuration.DB_SERVER_NAME_PLACEHOLDER, serverName);

// Add Infraestructure dependencies
builder.Services.AddInfraestructure(connectionString);
#endregion

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
