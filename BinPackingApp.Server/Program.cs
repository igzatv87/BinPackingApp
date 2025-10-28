using BinPackingApp.Server.Components;
using BinPackingApp.Server.Services;

namespace BinPackingApp.Server
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorComponents()
                .AddInteractiveServerComponents();

            // Register the HttpClient for the API service
            builder.Services.AddHttpClient<IFleetApiService, FleetApiService>(client =>
            {
                client.BaseAddress = new Uri("https://esa.instech.no/");
            });
            builder.Services.AddScoped<IBinPackService, BinPackService>();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseAntiforgery();

            app.MapStaticAssets();
            app.MapRazorComponents<App>()
                .AddInteractiveServerRenderMode();

            app.Run();
        }
    }
}
