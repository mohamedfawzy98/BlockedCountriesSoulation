
using BlockedCountries.Application.InterFaces;
using BlockedCountries.Infrastructure.Background;
using BlockedCountries.Infrastructure.Clients;
using BlockedCountries.Infrastructure.Repositories;
using BlockedCountries.Infrastructure.Services;
using Microsoft.OpenApi.Models;
using Polly;
using Polly.Extensions.Http;

namespace BlockedCountries.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region Services
            // Add services to the container.

            builder.Services.AddControllers();
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "BlockedCountries API", Version = "v1" });
            });



            builder.Services.AddSingleton<IBlockedCountryRepository, InMemoryBlockedCountryRepository>();
            builder.Services.AddSingleton<ILogRepository, InMemoryLogRepository>();

            builder.Services.AddHttpClient<IIpGeolocationClient, IpapiGeolocationClient>();

            builder.Services.AddScoped<IBlockedCountryService, BlockedCountryService>();

            builder.Services.AddHostedService<TemporalCleanupService>();

            static IAsyncPolicy<HttpResponseMessage> GetRetryPolicy() =>
                HttpPolicyExtensions
                    .HandleTransientHttpError()
                    .WaitAndRetryAsync(new[] { TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(2) });

            builder.Services.AddHttpClient<IIpGeolocationClient, IpapiGeolocationClient>(client =>
            {
                client.BaseAddress = new Uri(builder.Configuration.GetValue<string>("ipgeolocation:BaseUrl") ?? "https://api.ipgeolocation.io/ipgeo");
                client.Timeout = TimeSpan.FromSeconds(6);
            })
            .AddPolicyHandler(GetRetryPolicy()); 
            #endregion


            var app = builder.Build();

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
