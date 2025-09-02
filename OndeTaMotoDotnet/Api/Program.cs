using System.Reflection;
using Microsoft.OpenApi.Models;


namespace OndeTaMotoDotnet.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(swagger =>
            {
                swagger.SwaggerDoc("", new OpenApiInfo
                {
                    Title = builder.Configuration["Swagger:Title"],
                    Description = "CP4 - .NET",
                    Contact = new OpenApiContact
                    {
                        Email = "guilhermeroma343@gmail.com",
                        Name = "Guilherme Romanholi Santos"
                    }
                });
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

                swagger.IncludeXmlComments(xmlPath);
            });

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
        }
    }
}