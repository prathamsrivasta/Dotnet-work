var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => "Hello my name is Pratham and I live in New Delhi");

app.MapGet("/contact", () => "Contact: pratham@example.com");

app.MapGet("/about", () => "I am learning .NET ASP.NET Core");

app.Run();