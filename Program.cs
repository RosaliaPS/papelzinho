
using AmigoOculto.Components;
using AmigoOculto.Data;
using AmigoOculto.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity.UI.Services;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.DataProtection;

var builder = WebApplication.CreateBuilder(args);

var noMonster = builder.Configuration["Papelzinho:Hospedagem"]
    == "MonsterASP";

// Configuracao da hospedagem
if (noMonster)
{
    var pastaPrivada = Path.GetFullPath(
        Path.Combine(
            builder.Environment.ContentRootPath,
            "..", "private"));

    var pastaChaves = Path.Combine(pastaPrivada, "keys");

    Directory.CreateDirectory(pastaPrivada);
    Directory.CreateDirectory(pastaChaves);

    builder.Configuration["ConnectionStrings:DefaultConnection"] =
        $"Data Source={Path.Combine(pastaPrivada, "papelzinho.db")}";

    builder.Services.AddDataProtection()
        .PersistKeysToFileSystem(new DirectoryInfo(pastaChaves))
        .SetApplicationName("Papelzinho");
}

// Blazor e Razor Pages
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddRazorPages();

// Banco de dados
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

// Autenticacao
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = true;

    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireNonAlphanumeric = true;

    options.Lockout.MaxFailedAccessAttempts = 5;

    options.Lockout.DefaultLockoutTimeSpan =
        TimeSpan.FromMinutes(5);
})
.AddEntityFrameworkStores<AppDbContext>()
.AddErrorDescriber<PortugueseIdentityErrorDescriber>();

// Cookies de autenticacao
builder.Services.ConfigureApplicationCookie(options =>
{
    options.Cookie.Name = "Papelzinho.Auth";

    options.Cookie.HttpOnly = true;

    options.Cookie.SameSite = SameSiteMode.Lax;

    options.Cookie.SecurePolicy =
        builder.Environment.IsDevelopment()
            ? CookieSecurePolicy.SameAsRequest
            : CookieSecurePolicy.Always;

    options.ExpireTimeSpan = TimeSpan.FromHours(8);

    options.SlidingExpiration = true;
});

builder.Services.AddAuthorization();

builder.Services.AddCascadingAuthenticationState();

// Servicos da aplicacao
builder.Services.AddScoped<SorteioService>();

builder.Services.AddScoped<EmailService>();

builder.Services.AddScoped<IEmailSender, IdentityEmailSender>();

builder.Services.AddScoped<IdentityLinkService>();

builder.Services.AddScoped<EnvioResultadoService>();

// Limitacao de solicitacoes
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode =
        StatusCodes.Status429TooManyRequests;

    options.GlobalLimiter =
        PartitionedRateLimiter.Create<HttpContext, string>(context =>
        {
            if (!HttpMethods.IsPost(context.Request.Method))
            {
                return RateLimitPartition.GetNoLimiter("livre");
            }

            var area = context.GetRouteValue("area")?
                .ToString()?.ToLowerInvariant();

            var pagina = context.GetRouteValue("page")?
                .ToString()?.ToLowerInvariant();

            if (area != "identity")
            {
                return RateLimitPartition.GetNoLimiter("livre");
            }

            int limite = pagina switch
            {
                "/account/login" => 15,
                "/account/register" => 3,
                "/account/forgotpassword" => 3,
                "/account/resendemailconfirmation" => 3,
                "/account/resetpassword" => 8,
                _ => 0
            };

            if (limite == 0)
            {
                return RateLimitPartition.GetNoLimiter("livre");
            }

            var ip = context.Connection.RemoteIpAddress?
                .ToString() ?? "desconhecido";

            return RateLimitPartition.GetFixedWindowLimiter(
                partitionKey: $"{ip}:{pagina}",
                factory: _ => new FixedWindowRateLimiterOptions
                {
                    PermitLimit = limite,
                    Window = TimeSpan.FromMinutes(5),
                    QueueLimit = 0,
                    AutoReplenishment = true
                });
        });

    options.OnRejected = async (context, cancellationToken) =>
    {
        context.HttpContext.Response.ContentType =
            "text/plain; charset=utf-8";

        await context.HttpContext.Response.WriteAsync(
            "Você realizou muitas solicitações. " +
            "Aguarde alguns minutos e tente novamente.",
            cancellationToken);
    };
});

var app = builder.Build();

// Inicializacao do banco de dados na hospedagem
if (noMonster)
{
    using var scope = app.Services.CreateScope();

    var db = scope.ServiceProvider
        .GetRequiredService<AppDbContext>();

    await db.Database.MigrateAsync();

    app.Logger.LogInformation(
        "Banco de dados do Papelzinho inicializado com sucesso.");
}

// Tratamento de erros
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler(
        "/Error",
        createScopeForErrors: true);

    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseRateLimiter();

app.UseAuthentication();

app.UseAuthorization();

app.UseAntiforgery();

app.MapStaticAssets();

app.MapRazorPages();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
