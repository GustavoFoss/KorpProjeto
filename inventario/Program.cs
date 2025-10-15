using korp_projeto.servico_inventario.Data;
using Microsoft.EntityFrameworkCore;

namespace korp_projeto.servico_inventario
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ===== CORS =====
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngularDev", policy =>
                {
                    policy.WithOrigins("http://localhost:4200") // Angular Dev
                          .AllowAnyHeader()
                          .AllowAnyMethod();
                });
            });

            // ===== Services =====
            builder.Services.AddDbContext<InventoryContext>(opt => opt.UseInMemoryDatabase("InventoryDb"));
            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ===== Middleware =====
            app.UseHttpsRedirection();

            // <<< Ativa CORS antes do MapControllers
            app.UseCors("AllowAngularDev");

            app.UseAuthorization();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapControllers(); // MapControllers deve vir depois do UseCors

            app.Run();
        }
    }
}
