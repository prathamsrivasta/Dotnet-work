using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/even/{num}", (int num) => // URL se number lena (Dynamic)
{
    if (num < 0)
    {
       return Results.BadRequest("Negative number are not allowed");
    }else if (num % 2 == 0)
    {
        return Results.Ok("Even Number");

    }
    return Results.Ok("Odd Number");

});



app.Run();