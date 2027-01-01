using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<StudentService>(); //it is used to register the StudentService class with the dependency injection container. The AddScoped method specifies that a new instance of StudentService will be created for each HTTP request and shared within that request.

var app = builder.Build();




app.MapGet("/percentage", (StudentService service) =>
{

    double res=service.CalculatePercentage(400,500);
    return res;
    
});

app.Run();

