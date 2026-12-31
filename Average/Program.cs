using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<StudentService>();

var app = builder.Build();




app.MapGet("/percentage", (StudentService service) =>
{

    double res=service.CalculatePercentage(400,500);
    return res;
    
});

app.Run();

