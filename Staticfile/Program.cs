var builder = WebApplication.CreateBuilder(args);



var app = builder.Build();

app.UseStaticFiles(); // it is used to enable the serving of static files (like HTML, CSS, JavaScript, images, etc.) from the wwwroot folder or any other specified folder in the application. It allows the application to serve these files directly to clients without requiring additional processing or routing.

app.Run();

