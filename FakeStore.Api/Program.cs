using AutoBogus;
using FakeStore.Api;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("ReactFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173", "https://mrvzlo.github.io").AllowAnyHeader().AllowAnyMethod();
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
app.MapGet("/products", (int page = 0, int count = 20) => Product.GenerateList(page, count)).WithOpenApi();
app.MapGet("/products/{id}/related", (string id) => Product.GenerateList(0, 6)).WithOpenApi();
app.MapGet("/products/{id}/reviews", (string id) => Review.GenerateList(id)).WithOpenApi();
app.MapGet("/products/{id}", (string id) => Product.Generate(id)).WithOpenApi();


app.Run();
