
using EventPlanner.Audit;
using EventPlanner.Persistence;
using EventPlanner.Persistence.Interface;
using EventPlanner.Persistence.Repositories;
using EventPlanner.Rapport;
using Microsoft.EntityFrameworkCore;
using MongoDB.Bson.Serialization;
using MongoDB.Bson.Serialization.Serializers;

namespace EventPlanner
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            string connectionString = builder.Configuration.GetConnectionString("EventPlannerConnection");
            var serverVersion = ServerVersion.AutoDetect(connectionString);
            builder.Services.AddDbContext<EventPlannerDbContext>(options => options.UseMySql(connectionString, serverVersion));

            BsonSerializer.RegisterSerializer( new ObjectSerializer(type => true));

            builder.Services.AddScoped<ILocatieRepository, LocatieRepository>();
            builder.Services.AddScoped<IEvenementRepository, EvenementRepository>();
            builder.Services.AddScoped<ITaakRepository, TaakRepository>();
            builder.Services.AddScoped<IAuditRepository, AuditRepository>();
            builder.Services.AddScoped<IRapportRepository, RapportRepository>();

            builder.Services.AddControllers();
            // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
            builder.Services.AddOpenApi();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
