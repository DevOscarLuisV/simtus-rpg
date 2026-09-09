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
                    policy.SetIsOriginAllowed(_ => true)
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            builder.Services.AddControllers();

            builder.Services.AddScoped<IPersonajeServices, PersonajeServices>();
            builder.Services.AddScoped<ICombateServices, CombateServices>();
            builder.Services.AddScoped<ICuentaServices, CuentaServices>();
            builder.Services.AddScoped<IInventarioServices, InventarioServices>();
            builder.Services.AddScoped<ITiendaServices, TiendaServices>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();

            builder.Services.AddSwaggerGen(c =>
            {
                c.CustomSchemaIds(type => type.FullName);
            });

            var app = builder.Build();

            app.UseCors("PermitirTodo");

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