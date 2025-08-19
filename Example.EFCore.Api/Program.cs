using Example.EFCore.Application.Interfaces;
using Example.EFCore.Infrastructure.Contexts;
using Example.EFCore.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

#region Web Application Builder
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddRouting(options => options.LowercaseUrls = true);
builder.Services.AddSwaggerGen();
#endregion Web Application Builder

builder.Services.AddDbContext<AppDbContext>((sp, opt) =>
{
    opt.UseSqlServer(builder.Configuration.GetConnectionString("Default"), sql =>
    {
        sql.CommandTimeout(30);
        sql.EnableRetryOnFailure(
            maxRetryCount: 5,
            maxRetryDelay: TimeSpan.FromSeconds(10),
            errorNumbersToAdd: null
        );
    });

    //opt.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
});

//Configuración de los servicios de la aplicación.
builder.Services.AddScoped<IProductosRepository, ProductosRepository>();

#region Web Application
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
#endregion Web Application