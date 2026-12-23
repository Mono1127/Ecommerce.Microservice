using Catalog.Application.Mappers;
using Catalog.Application.Queries;
using Catalog.Core.Repositroies;
using Catalog.Infrastructure.Data.Context;
using Catalog.Infrastructure.Repositroies;
using Microsoft.OpenApi;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi


builder.Services.AddAutoMapper(typeof(ProductMappingProfile).Assembly);

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblies(Assembly.GetExecutingAssembly(),
 Assembly.GetAssembly(typeof(GetProductByIdQuery))));

builder.Services.AddScoped<ICatalogContext , CatalogContext>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IBrandRepository, ProductRepository>();
builder.Services.AddScoped<ITypeRepository, ProductRepository>();

builder.Services.AddApiVersioning(options =>
{
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.DefaultApiVersion = new Asp.Versioning.ApiVersion(1,0); 
    options.ReportApiVersions = true;
});



builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc(
        "v1", new OpenApiInfo
        {
            Title = "Catalog API",
            Version = "v1",
            Description = "Catalog API for Catalog Microservice in Ecommerce project",
            Contact = new OpenApiContact
            {
                Name = "Mohand Wael",
                Email = "mohand.wael27@gmail.com"
            }
        });

}
    
);
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
