using AniMarket_app.Data;
using AniMarket_app.Models;
using Microsoft.AspNetCore.Identity;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace AniMarket_app.Bot
{
    public class AniMarketBot
    {
        private readonly Dictionary<long, RegistrationState> _registrationStates = new();
        private readonly IServiceScopeFactory _scopeFactory;

        public AniMarketBot(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }
        public string getBotUsername()
        {
            return "anime_market_bot";
        }

        public string getBotToken()
        {
            return "7330670491:AAHmJwUGzlfWjuXvxVbmKub2U3GHwK68STY";
        }

        public async Task onUpdateReceived(Update update, ITelegramBotClient botClient, CancellationToken token)
        {
            try
            {
                var message = update.Message;
                var callback = update.CallbackQuery;

                if (callback != null)
                {
                    var chatId = callback.Message.Chat.Id;
                    switch (callback.Data)
                    {
                        case "registration":
                            _registrationStates[chatId] = new RegistrationState { Step = RegistrationStep.Username };
                            await botClient.SendTextMessageAsync(chatId, "Отлично, введите ваше имя");
                            return;
                    }
                    return;
                }
                if (message?.Type == MessageType.Text && message.Text == "/start")
                {
                    var inlineKeyboard = new InlineKeyboardMarkup(
                        new List<InlineKeyboardButton[]>
                        {
                            new[] {InlineKeyboardButton.WithCallbackData("Регистрация", "registration")}});
                    await botClient.SendTextMessageAsync(
                        message.Chat.Id,
                        "Привет!",
                        replyMarkup: inlineKeyboard);
                    return;
                }
                if (message?.Type == MessageType.Text)
                {
                    var chatId = message.Chat.Id;
                    var text = message.Text;
                    if (_registrationStates.TryGetValue(chatId, out var state))
                    {
                        switch (state.Step)
                        {
                            case RegistrationStep.Username:
                                state.Username = text.Trim();
                                state.Step = RegistrationStep.Email;
                                await botClient.SendTextMessageAsync(chatId, "Введите почту");
                                break;
                            case RegistrationStep.Email:
                                state.Email = text.Trim();
                                state.Step = RegistrationStep.Password;
                                await botClient.SendTextMessageAsync(chatId, "Введите пароль");
                                break;
                            case RegistrationStep.Password:
                                state.Password = text.Trim();
                                string hash = BCrypt.Net.BCrypt.HashPassword(state.Password);
                                state.Password = hash;
                                using (var scope = _scopeFactory.CreateScope())
                                {
                                    var _adb = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

                                    var user = new Users
                                    {
                                        Username = state.Username,
                                        Email = state.Email,
                                        Password = state.Password,
                                        Role = "Клиент"
                                    };

                                    _adb.Users.Add(user);
                                    await _adb.SaveChangesAsync();
                                }
                                _registrationStates.Remove(chatId);
                                await botClient.SendTextMessageAsync(chatId, "Регистрация завершена! Теперь выполните вход на сайте. Хороших покупок!");
                                break;
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }
        }
    }
}
