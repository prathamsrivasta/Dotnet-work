var builder = WebApplication.CreateBuilder(args); // app banane ki taiyari
var app = builder.Build();                        // app ban gayi

app.MapGet("/", () => "Hello World!");            // GET / par ye jawab do

app.Run();                                        // server chalu karo