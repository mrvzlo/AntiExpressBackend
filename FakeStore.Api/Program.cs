using AutoBogus;
using FakeStore.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod();
    });
});

AutoFaker.Configure(x =>
{
    x.WithRecursiveDepth(3);
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("ReactFrontend");

app.MapGet("/", () => Results.Ok("FakeStore API is running")).WithOpenApi();
app.MapGet("/products", () =>
{
    return Product.GenerateList();
})
.WithOpenApi();

app.Run();
