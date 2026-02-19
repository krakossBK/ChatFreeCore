using ChatFreeCore;
using ChatFreeCore.AppCode;
using ChatFreeCore.DAL;
using ChatFreeCore.Hubs;
using ChatFreeCore.Infrastructure.Behaviors;
using ChatFreeCore.Infrastructure.Middleware;
using Mapster;
using MapsterMapper;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Unicode;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);
IServiceCollection services = builder.Services;

services.AddHealthChecks();
services.AddControllersWithViews()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.PropertyNamingPolicy = null);
services.AddSingleton(HtmlEncoder.Create(UnicodeRanges.BasicLatin, UnicodeRanges.Cyrillic));

services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.ExpireTimeSpan = TimeSpan.FromMinutes(20);
        options.SlidingExpiration = true;
        options.LoginPath = "/Login";
        options.AccessDeniedPath = "/Login/";
    })
    .AddBearerToken();

services.AddDistributedMemoryCache();
services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

//       ✅       подключаем сервисы SignalR
services.AddSignalR(c =>
{
    c.EnableDetailedErrors = true;
    // todo update js version
    // todo show MaxIncomingWebSocketMessageSizei нужно ли?
    //             /*
    //                  
    //                 Connection started reconnecting before invocation result was received.
    //                 https:// stackoverflow.com/questions/35031570/signalr-wait-for-connection-to-be-re-established-before-invoking-methods
    //                 https:// barwicktechnology.com/2020/03/23/signalr-modify-the-max-websocket-message-size/
    //                 Я нашел решение. Это было довольно просто с одной строкой в ​​классе Startup. \
    //                 Это снимает ограничение, устанавливая его равным нулю. 
    //                 Я знаю, что это не лучшая практика, 
    //                 но это приложение для интрасети, в котором я контролирую клиентский код, поэтому я не беспокоюсь, 
    //                 поскольку мне нужны большие сообщения менее чем в 1% случаев.  
    //                  
    //                  */
    //             GlobalHost.Configuration.MaxIncomingWebSocketMessageSize = null;
    //
    //             GlobalHost.Configuration.ConnectionTimeout = TimeSpan.FromMinutes(30);
    //             GlobalHost.Configuration.DisconnectTimeout = TimeSpan.FromSeconds(15);
    //
    //             app.MapSignalR(hubConfiguration);
});




services.AddHttpContextAccessor();

// добавление кэширования
services.AddMemoryCache();
services.AddOutputCache();
// добавление кэширования

services
    .AddDbContext<ChatFreCoreDbContext>(
        options => options.UseNpgsql(builder.Configuration.GetConnectionString("connStr"), c => c
                .UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)
                .MigrationsAssembly(typeof(Program).Assembly))
            //todo fixme
            .ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning))
            //.UseLazyLoadingProxies()
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking)
            .EnableDetailedErrors()
            .EnableSensitiveDataLogging()
    )
    .AddScoped<IAppDbContext, ChatFreCoreDbContext>();

services.AddMediatR(config =>
{
    config.RegisterServicesFromAssemblyContaining<Program>();
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingPipelineBehavior<,>));
});

services.AddDistributedMemoryCache();
services.AddSession();

services.AddMapster();
services.AddSingleton<Mapping>();

TypeAdapterConfig.GlobalSettings.Scan(AppDomain.CurrentDomain.GetAssemblies());
services.AddSingleton(TypeAdapterConfig.GlobalSettings);
services.AddScoped<IMapper, ServiceMapper>();


/*
services.AddScoped<SM>();
services.AddScoped<IUserContext>(sp => sp.GetRequiredService<SM>());
services.AddScoped<AdHelper>();
services.AddScoped<TickersHelper>();
services.AddScoped<UserHelper>();
services.AddScoped<ChatService>();
services.AddScoped<PushHelper>();
services.AddScoped<MailHelper>();
services.AddScoped<IMailService, MailHelper>();
services.AddScoped<OffersHelper>();
services.AddScoped<OfferLogicHelper>();
services.AddScoped<SendMessageToAdCreator>();
services.AddScoped<SearchHelper>();
services.AddScoped<RoumsHelper>();
services.AddScoped<OkdpHelper>();
services.AddScoped<RegionHelper>();
services.AddScoped<TownHelper>();
services.AddScoped<AdFilesHelper>();
services.AddScoped<UserFilesHelper>();
services.AddScoped<PhotoService>();
services.AddScoped<ParserDrWeb>();
services.Configure<LocalStoreConfig>(c => c.BasePath ??= Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DContent"));
services.AddScoped<LocalStoreService>();
services.AddScoped<P>();
services.AddDaDataConfig();
services.AddDaDataFaConfig();
services.AddDaDataFaFindIdConfig();

services.AddScoped<AdOfferService>();
services.AddScoped<EdsService>();
services.AddScoped<DocxService>();
services.AddScoped<TelegramService>();
services.AddScoped<SmsRuHelper>();
services.AddScoped<SmsIntRuHelper>();
services.AddScoped<PoaClient>();
services.AddScoped<UserSearchFilterHelper>();
services.AddSingleton<IDateProvider, DateProvider>();

services.AddTransient<IClaimsTransformation, CustomClaimsTransformation>();

services.AddScoped<OkpdSearchTreeQuery>();


services.AddOptions<appSettings>()
    .BindConfiguration("appSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart();
services.AddOptions<TelegramOptions>()
    .BindConfiguration("appSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart();
services.AddOptions<DocxServiceConfig>()
    .BindConfiguration("appSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart();
services.AddOptions<EdsServiceConfig>()
    .BindConfiguration("appSettings")
    .ValidateDataAnnotations()
    .ValidateOnStart();

// services.AddScoped<UserHelper>();
*/



/*
// Quartz.Extensions.Hosting allows you to fire background service that handles scheduler lifecycle
// Quartz.Extensions.Hosting позволяет запускать фоновую службу, которая управляет жизненным циклом планировщика.
services.AddQuartzHostedService(options =>
{
    // when shutting down we want jobs to complete gracefully
    options.WaitForJobsToComplete = true;
});
services.AddQuartz(q =>
{
    q.SchedulerId = "Scheduler-CloseAdAndSendEmail";
    // q.AddJobAndTrigger<CloseAdAndSendEmail>(builder.Configuration.GetSection("Quartz"));
    q.SchedulerId = "Scheduler-TimerEmailSubScription";
    // q.AddJobAndTrigger<TimerEmailSubScription>(builder.Configuration.GetSection("Quartz"));
});
services.AddTransient<CloseAdAndSendEmail>();
services.AddTransient<TimerEmailSubScription>();
/* временное решение для того чтобы запустить проверку отправки писем по емайл * /


*/

services.AddControllers();
var redisCacheOptions = new RedisCacheOptions();
builder.Configuration.GetSection(nameof(RedisCacheOptions)).Bind(redisCacheOptions);

////services.AddStackExchangeRedisCache(options => {
////    options.Configuration = configuration["RedisCacheOptions:Configuration"];
////});



var app = builder.Build();



/*
// для выполнения миграций боевой базы данных 
using (var scope = app.Services.CreateScope())
await using (var db = scope.ServiceProvider.GetRequiredService<ChatFreCoreDbContext>())
{
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    var migrations = (await db.Database.GetPendingMigrationsAsync()).ToList();
    if (migrations.Count != 0)
    {
        foreach (var migration in migrations)
            logger.LogInformation(migration);

        await db.Database.MigrateAsync();
    }
}
*/




/*
 metanit.com/sharp/efcore/2.2.php
Метод Migrate
В некоторых случаях, например, в приложениях с локальной базой данных (SQLite в UWP), 
мы можем выполнять миграции в процессе выполнения приложения. 
Для этого определен метод Database.Migrate() или его асинхронный двойник - Database.MigrateAsync(), 
который можно вызвать через объект контекста:
using Microsoft.EntityFrameworkCore;
 
using (ApplicationContext db = new ApplicationContext())
{
    db.Database.Migrate();  // миграция
    await db.Database.MigrateAsync(); // асинхронный метод для миграции
Стоит учитывать, 
что перед вызовом этого метода не следует вызывать метод EnsureCreated, 
который обходит миграции при создании базы данных, 
что вызывает ошибку при выполнении метода Migrate.

Чтобы задействовать этот метод,
необходимо подключить пространство имен Microsoft.EntityFrameworkCore
 
 */



/*
app.ConfigureStatic();
*/


if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    //////// обработка ошибок HTTP
    //////app.UseStatusCodePages(async statusCodeContext =>
    //////{
    //////    var response = statusCodeContext.HttpContext.Response;
    //////    var path = statusCodeContext.HttpContext.Request.Path;

    //////    response.ContentType = "text/plain; charset=UTF-8";
    //////    if (response.StatusCode == 403)
    //////    {
    //////        await response.WriteAsync($"Path: {path}. Access Denied ");
    //////    }
    //////    else if (response.StatusCode == 404)
    //////    {
    //////        await response.WriteAsync($"Resource {path} Not Found");
    //////    }
    //////});

    app.UseDeveloperExceptionPage();
    //app.UseExceptionHandler("/Error");
    //app.UseStatusCodePagesWithReExecute("/Error/{0}");
}

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();
app.UseSession();

app.Map("/error/{statusCode}", (int statusCode) => $"Error. Status Code: {statusCode}");

app.MapHealthChecks("/health");
app.UseFluentValidationExceptionHandler();
app.MapDefaultControllerRoute();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}"
);




/*
app.AddAdmin();
*/


app.MapHub<ChatHub>("/chathub");

app.Run();


//var builder = WebApplication.CreateBuilder(args);

//// Add services to the container.
//services.AddControllersWithViews();

//var app = builder.Build();

//// Configure the HTTP request pipeline.
//if (!app.Environment.IsDevelopment())
//{
//    app.UseExceptionHandler("/Home/Error");
//    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
//    app.UseHsts();
//}

//app.UseHttpsRedirection();
//app.UseRouting();

//app.UseAuthorization();

//app.MapStaticAssets();

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}")
//    .WithStaticAssets();


//app.Run();
