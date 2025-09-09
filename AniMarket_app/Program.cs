using AniMarket_app.Data;
using Microsoft.EntityFrameworkCore;
using System;
using Telegram.Bot.Polling;
using Telegram.Bot.Types.Enums;
using Telegram.Bot;
using AniMarket_app.Bot;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login/LoginPage";
    });

builder.Services.AddControllersWithViews();
builder.Services.AddScoped<AniMarketBot>();
builder.Services.AddSession();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

using (var scope = app.Services.CreateScope())
{
    var bot = scope.ServiceProvider.GetRequiredService<AniMarketBot>();
    var botClient = new TelegramBotClient(bot.getBotToken());
    var cts = new CancellationTokenSource();

    await botClient.DeleteWebhookAsync(cancellationToken: cts.Token);

    botClient.StartReceiving(
        async (client, update, token) => await bot.onUpdateReceived(update, client, token),
        (client, exception, token) =>
        {
            Console.WriteLine(exception.Message);
            return Task.CompletedTask;
        },
        new ReceiverOptions { AllowedUpdates = Array.Empty<UpdateType>(), ThrowPendingUpdates = true },
        cts.Token
    );

    Console.WriteLine("Бот запущен!");
}

app.Run();
