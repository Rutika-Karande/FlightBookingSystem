
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace FlightBookingAPI_GATEWAY
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.



            // Add CORS policy
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowAngular",
                    policy =>
                    {
                        policy.AllowAnyOrigin() 
                              .AllowAnyMethod()
                              .AllowAnyHeader();
                    });
            });



            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);
            builder.Services.AddOcelot();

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

            //app.UseHttpsRedirection();

          
        

            // Use CORS
            app.UseCors("AllowAngular");

            app.UseAuthorization();


            app.MapControllers();
            app.UseOcelot();
            app.Run();
        }
    }
}
