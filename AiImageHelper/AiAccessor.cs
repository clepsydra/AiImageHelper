using System.IO;
using System.Text;
using System.Windows;
using AiImageHelper.Config;
using Newtonsoft.Json;
using OpenAI.Chat;

namespace AiImageHelper
{
    internal class AiAccessor
    {
        private static ChatClient? client;
        //private static ChatClient? simpleTasksClient;

        private static Func<string, Task>? ErrorHandler;

        public static async Task Initialize(Func<string, Task> errorHandler)
        {
            ErrorHandler = errorHandler;

            if (string.IsNullOrEmpty(ConfigProvider.ApiKey))
            {
                await Speaker.Say(PredefinedMessages.MissingOpenAiKey);
                return;
            }

            InitClient();
        }

        private static void InitClient()
        {
            string model = "gpt-6-luna";

            string apiKey = ConfigProvider.ApiKey;
            client = new(model: model, apiKey: apiKey);
        }

        private async static Task OnErrorOccurred(string message)
        {
            if (ErrorHandler == null)
            {
                throw new Exception("Error Handler not defined");
            }

            await ErrorHandler(message);
        }

        public static async Task<string> AskAi(List<ChatMessage> chatHistory)
        {
            if (client == null)
            {
                await OnErrorOccurred("Client not available");
                return string.Empty;
            }

            ChatCompletion completion = await client.CompleteChatAsync(chatHistory);

            var fullText = new StringBuilder();
            foreach (var content in completion.Content)
            {
                fullText.AppendLine(content.Text);
            }

            return fullText.ToString().Trim();
        }

        //public static async Task<string> AskAi(string message)
        //{
        //    if (simpleTasksClient == null)
        //    {
        //        await OnErrorOccurred("simpleTasksClient not available");
        //        return string.Empty;
        //    }

        //    List<ChatMessage> chatHistory = [new UserChatMessage(message)];

        //    ChatCompletion completion = await simpleTasksClient.CompleteChatAsync(chatHistory);

        //    var fullText = new StringBuilder();
        //    foreach (var content in completion.Content)
        //    {
        //        fullText.AppendLine(content.Text);
        //    }

        //    return fullText.ToString().Trim();
        //}
    }
}
