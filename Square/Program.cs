var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/square/{num}", (int num) => // URL se number lena (Dynamic)
{
    int res=num*num;
    return $"the square of {num} is: {res}";
});

// app.MapGet("/square/", () => // Code mein khud number dena (Fixed)
// {   
//     int num =5;
//     int res=num*num;
//     return $"the square of {num} is: {res}";
// });



app.Run();