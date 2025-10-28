// Web.API/Program.cs
using FluentValidation;
using Microsoft.EntityFrameworkCore;
using Kaits.Infrastructure.Persistence;
using Kaits.Application.Validators;
//using FluentValidation.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Configuración de DbContext
builder.Services.AddDbContext<KaitsDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("DefaultConnection"),
		b => b.MigrationsAssembly("Kaits.Web.API")));

// MediatR
builder.Services.AddMediatR(cfg =>
	cfg.RegisterServicesFromAssembly(typeof(CrearPedidoCommandValidator).Assembly));

// FluentValidation
//builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssembly(typeof(CrearPedidoCommandValidator).Assembly);

// Controllers
builder.Services.AddControllers();

// CORS
builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowReactApp", policy =>
	{
		policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
			  .AllowAnyHeader()
			  .AllowAnyMethod();
	});
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new()
	{
		Title = "Kaits API",
		Version = "v1",
		Description = "API para gestión de pedidos - Examen Técnico"
	});
});

// Logging
builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();

var app = builder.Build();

// Middleware de manejo de excepciones global
app.UseExceptionHandler(errorApp =>
{
	errorApp.Run(async context =>
	{
		context.Response.StatusCode = 500;
		context.Response.ContentType = "application/json";

		var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
		logger.LogError("Error no controlado en la aplicación");

		await context.Response.WriteAsJsonAsync(new
		{
			message = "Ha ocurrido un error interno en el servidor"
		});
	});
});

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.UseSwagger();
	app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// Aplicar migraciones automáticamente en desarrollo
if (app.Environment.IsDevelopment())
{
	using var scope = app.Services.CreateScope();
	var dbContext = scope.ServiceProvider.GetRequiredService<KaitsDbContext>();

	try
	{
		dbContext.Database.Migrate();
		app.Logger.LogInformation("Base de datos migrada exitosamente");
	}
	catch (Exception ex)
	{
		app.Logger.LogError(ex, "Error al migrar la base de datos");
	}
}

app.Run();