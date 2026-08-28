using JuegoApi.Servicios.Interfaces;
using JuegoApi.Servicios.Implementations;

namespace JuegoApi
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddCors(options =>
            {
                options.AddPolicy("PermitirTodo", policy =>
                {
                    policy.WithOrigins("http://localhost:4200")
                  .AllowAnyMethod()
                  .AllowAnyHeader();
                });
            });

            // Add services to the container.
            builder.Services.AddControllers();

            // ---> REGISTRO DE SERVICIOS <---
            builder.Services.AddScoped<IPersonajeServices, PersonajeServices>();
            builder.Services.AddScoped<ICombateServices, CombateServices>();
            builder.Services.AddScoped<ICuentaServices, CuentaServices>();
            builder.Services.AddScoped<IInventarioServices, InventarioServices>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            // ---> SOLUCIÓN A SWAGGER (ERROR 500) <---
            builder.Services.AddSwaggerGen(c =>
            {
                c.CustomSchemaIds(type => type.FullName);
            });

            var app = builder.Build();

            app.UseCors("PermitirTodo");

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
        }
    }
}