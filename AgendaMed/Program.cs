using AgendaMed.Components;
using AgendaMed.Data;
using Microsoft.EntityFrameworkCore;

namespace AgendaMed;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        // Banco MySQL: a string de conexão fica no appsettings.json
        // Cada operação do CRUD usa seu próprio contexto, sem compartilhar edições pendentes.
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseMySQL(builder.Configuration.GetConnectionString("DefaultConnection")!));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error");
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
        app.UseHttpsRedirection();

        app.UseAntiforgery();

        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}
