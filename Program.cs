<<<<<<< HEAD
using Microsoft.AspNetCore.RateLimiting;
var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCors(options => {
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});
=======


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("MyPolicyCors", policy =>
    {
        policy.WithOrigins("http://127.0.0.1:5500").AllowAnyMethod().AllowAnyHeader();
    });
});

// Add services to the container.

>>>>>>> 5ec25fee35595972b0686ae6a110f9d54de7e251
builder.Services.AddControllers();

var app = builder.Build();

app.UseHttpsRedirection();

app.UseCors();

app.UseAuthorization();
<<<<<<< HEAD

app.MapControllers(); 

app.Run();
=======
app.UseCors("MyPolicyCors");
app.MapControllers();
app.Run();
>>>>>>> 5ec25fee35595972b0686ae6a110f9d54de7e251
