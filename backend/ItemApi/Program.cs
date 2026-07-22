using ItemApi.Data;
using ItemApi.Repositories;
using ItemApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// ✅ CORS FIX
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyMethod()
                        .AllowAnyHeader());
});

builder.Services.AddSingleton<DbHelper>();
builder.Services.AddScoped<ItemRepository>();
builder.Services.AddScoped<ItemService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ✅ IMPORTANT
app.UseCors("AllowAll");

app.MapControllers();

app.Run();