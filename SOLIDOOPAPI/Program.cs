using Microsoft.EntityFrameworkCore;
using SOLIDOOPAPI.Data;
using SOLIDOOPAPI.Interfaces;
using SOLIDOOPAPI.Repository;
using SOLIDOOPAPI.Service;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IProductInterface, ProductRepository>();
builder.Services.AddScoped<IProductTypeRepository, ProductTypeRepository>();

builder.Services.AddScoped<ProductService>();
//builder.Services.AddScoped<ProductTypeService>();

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
