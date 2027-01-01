var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers(); // Add services to the container.

var app = builder.Build();

app.MapControllers(); // it is used to map the controller endpoints to the application. It enables the routing of incoming HTTP requests to the appropriate controller actions based on the defined routes



app.Run();


