using Telegram.Bot;

namespace tg_geniusid
{

    internal class Program
    {
        static bool complaint = false;
        //static UsersStorage usersStorage = new UsersStorage();
        static TelegramBotClient bot = new TelegramBotClient("8238026010:AAFjJbzy9MnAWhU492HSIaPfHtk0DyyTdgY");

        static async Task Main(string[] args)
        {
            var me = await bot.GetMe();
            Console.WriteLine($"Hello, World! I am user {me.Id} and my name is {me.FirstName}.");

            bot.OnUpdate += Bot_OnUpdate;

            Console.ReadKey();
        }

        private static async Task Bot_OnUpdate(Telegram.Bot.Types.Update update)
        {
            if (update.Message.Text == "/start")
            {
                await bot.SendMessage(update.Message.Chat.Id, "Что ты хочешь сделать? (напиши цифру одного из вариантов снизу)");
                await bot.SendMessage(update.Message.Chat.Id, "1. Играть");
                await bot.SendMessage(update.Message.Chat.Id, "2. Пожаловаться");
                await bot.SendMessage(update.Message.Chat.Id, "3. Выйти");
                return;
            }
            if (update.Message.Text == "1")
            {
                if (update.Messenge.Text == "1")
                {
                    await bot.SendMessage(update.Messenge.Chat.Id, "2+2*4=?");
                    if (update.Messenge.Text == "6")
                    {
                        await bot.SendMessage(update.Messenge.Chat.Id, "Верно");
                    }
                    else
                    {
                        await bot.Update(update.Messange.Chat.Id, "Не верно");
                    }
                }
                if (update.Messenge.Text == "5")
                {
                    await bot.Update(update.Messenge.Chat.Id, "Хорошего дня!");
                }
            }
            if (update.Message.Text == "2")
            {
                if (!complaint)
                {

                    await bot.SendMessage(update.Message.Chat.Id, "Введите свою жалобу");
                }

                else
                {
                impudent:
                    if (update.Message.Text != "")
                    {
                        File.AppendAllText("Книга жалоб.txt", update.Message + Environment.NewLine);
                        await bot.SendMessage(update.Message.Chat.Id, "Спасибо за ваше мнение, мы его обязательно учтём! (нет)");
                    }
                    else
                    {
                        await bot.SendMessage(update.Message.Chat.Id, "Я сказал ВВЕДИТЕ вашу жалобу");
                        goto impudent;
                    }
                }
                complaint = true;


                return;
            }
            if (update.Message.Text == "3") ;
            //await bot.SendMessage(update.Message.Chat.Id, update.Message.Text);
        }
    }

}
