using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

class Program
{
    static void Main(String[] args)
    {
        string BotToken = "8128001917:AAEyO_7dnfHJkHs9IjlZNQiq4UtrLUwSE0k";
        var Bot = new TelegramBotClient(BotToken);

        Bot.StartReceiving(UpdateHandler, ErrorHandler);

        Console.WriteLine("Бот запущен!");
        Console.ReadLine();
    }

    //Срабатывает при сообщении от пользователя
    static async Task UpdateHandler(ITelegramBotClient Bot, Update Update, CancellationToken Token)
    {
        var ChatId = Update.Message.Chat.Id;
        var User = Update.Message.From;
        var UserMessageText = Update.Message.Text;

        string[] UserMessageParts = UserMessageText.Split(" ");
        string[] Variants = { "Камень", "Ножницы", "Бумага" };
        string UserChoice = "";

        if (!File.Exists(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt"))
        {
            await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", ["0", "0"]);
        }

        Random Random = new Random();

        int UserWins = Convert.ToInt32(File.ReadAllLines(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt")[0]);
        int ComputerWins = Convert.ToInt32(File.ReadAllLines(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt")[1]);

        Console.WriteLine(User.Username + " - " + UserMessageText + " (" + UserWins + ":" + ComputerWins + ")");

        switch (UserMessageText)
        {
            case "/start":
                {
                    await SendButtons(Bot, ChatId);
                    break;
                }

            case "Информация":
                {
                    await Bot.SendMessage(ChatId, "Ваши победы: " + UserWins + " / Ваши проигрыши: " + ComputerWins);
                    break;
                }

            default:
                {
                    UserChoice = UserMessageText;

                    if (UserChoice != "" & UserChoice != "Статистика")
                    {
                        await Check(Bot, ChatId, UserChoice, Variants[Random.Next(Variants.Length)], UserWins, ComputerWins, User);
                    }

                    break;
                }
        }
    }

    //Ошибки
    static Task ErrorHandler(ITelegramBotClient Bot, Exception Except, CancellationToken Token)
    {
        Console.WriteLine("Ошибка - " + Except.Message);
        return Task.CompletedTask;
    }

    static async Task SendButtons(ITelegramBotClient Bot, long ChatId)
    {
        var Buttons = new ReplyKeyboardMarkup(new[]
        {
        new[] { new KeyboardButton("Камень") },
        new[] { new KeyboardButton("Ножницы") },
        new[] { new KeyboardButton("Бумага") },
        new[] { new KeyboardButton("Информация") }
    })
        {
            ResizeKeyboard = true
        };

        await Bot.SendMessage(ChatId, "Привет! Давай поиграем в камень-ножницы-бумага!", replyMarkup: Buttons);
    }

    static async Task Check(ITelegramBotClient Bot, long ChatId, string UserChoice, string ComputerChoice, int UserWins, int ComputerWins, User User)
    {
        string BothChoices = UserChoice + " " + ComputerChoice;

        Console.WriteLine(BothChoices);

        if (UserChoice == "Бумага")
        {
            UserChoice = "Бумагу";
        }

        if (ComputerChoice == "Бумага")
        {
            ComputerChoice = "Бумагу";
        }

        await Bot.SendMessage(ChatId, "Ты выбрал " + UserChoice.ToUpper() + ", а я выбрал " + ComputerChoice.ToUpper());

        switch (BothChoices)
        {
            case "Камень Камень":
                {
                    await Bot.SendMessage(ChatId, "Ничья!");
                    break;
                }
            case "Камень Ножницы":
                {
                    await Bot.SendMessage(ChatId, "Ты победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins + 1), Convert.ToString(ComputerWins)]);
                    break;
                }
            case "Камень Бумага":
                {
                    await Bot.SendMessage(ChatId, "Я победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins), Convert.ToString(ComputerWins + 1)]);
                    break;
                }



            case "Ножницы Камень":
                {
                    await Bot.SendMessage(ChatId, "Я победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins), Convert.ToString(ComputerWins + 1)]);
                    break;
                }
            case "Ножницы Ножницы":
                {
                    await Bot.SendMessage(ChatId, "Ничья!");
                    break;
                }
            case "Ножницы Бумага":
                {
                    await Bot.SendMessage(ChatId, "Ты победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins + 1), Convert.ToString(ComputerWins)]);
                    break;
                }



            case "Бумага Камень":
                {
                    await Bot.SendMessage(ChatId, "Ты победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins + 1), Convert.ToString(ComputerWins)]);
                    break;
                }
            case "Бумага Ножницы":
                {
                    await Bot.SendMessage(ChatId, "Я победил!");
                    await File.WriteAllLinesAsync(@"E:\Егор\Изучение C#\TelegramBot1RockPaperScissors\bases\" + User.Username + ".txt", [Convert.ToString(UserWins), Convert.ToString(ComputerWins + 1)]);
                    break;
                }
            case "Бумага Бумага":
                {
                    await Bot.SendMessage(ChatId, "Ничья!");
                    break;
                }
        }
    }
}
//
