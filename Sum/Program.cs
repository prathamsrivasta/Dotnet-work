using MyApp.Services;

var builder = WebApplication.CreateBuilder(args);

// builder.Services.AddScoped<SumService>();

var app = builder.Build();

// app.MapGet("/sum", (SumService s) => //Dipendency injection method
// {
//     int res = s.Sum(10,20);
//     return res;
// });

app.MapGet("/sum", () => // manual object creation
{   
    SumService s=new SumService();
    int res = s.Sum(10,20);
    return res;
});

app.Run();

