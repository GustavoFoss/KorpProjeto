using korp_projeto.servico_inventario.Data;
using Microsoft.EntityFrameworkCore;

namespace korp_projeto.servico_notaFiscal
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
            builder.Services.AddDbContext<BillingContext>(opt => opt.UseInMemoryDatabase("BillingDb"));
            builder.Services.AddControllers();
            builder.Services.AddHttpClient("inventory", c => c.BaseAddress = new Uri("https://localhost:7071/")); // porta do Inventory
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            var app = builder.Build();

            // ===== Middleware =====
            app.UseHttpsRedirection();

            app.UseCors("AllowAngularDev"); // <<< IMPORTANTE: ativar CORS aqui

            app.UseAuthorization();

            app.UseSwagger();
            app.UseSwaggerUI();

            app.MapControllers(); // MapControllers após UseCors

            app.Run();
        }
    }
}
