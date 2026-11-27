using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using Newtonsoft.Json;

namespace AiImageHelper.Config
{
    internal class ConfigProvider
    {
        private static ILogger logger = new Logger<ConfigProvider>();

        private static string? apiKey;

        public static string? ApiKey
        {
            get
            {
                EnsureInitialized();
                return apiKey;
            }
        }

        private static bool isInitialized = false;

        public static void SetApiKey(string newApiKey)
        {
            apiKey = newApiKey;
            Save();
        }

        public static void EnsureInitialized()
        {
            if (isInitialized)
            {
                return;
            }

            if (!File.Exists(ConfigFileName))
            {
                isInitialized = true;
                return;
            }

            try
            {
                string json = File.ReadAllText(ConfigFileName);

                var configModel = JsonConvert.DeserializeObject<ConfigStoreModel>(json);
                apiKey = configModel?.OpenAiApiKey;
            }
            catch(Exception ex)
            {
                logger.Log($"Exception occurred: {ex}");
            }
        }

        private static void Save()
        {
            if (string.IsNullOrEmpty(ApiKey))
            {
                return;
            }

            var configStoreModel = new ConfigStoreModel
            {
                OpenAiApiKey = ApiKey
            };

            string json = JsonConvert.SerializeObject(configStoreModel, Formatting.Indented);
            string fileName = ConfigFileName;

            try
            {
                if (File.Exists(fileName))
                {
                    File.Delete(fileName);
                }

                File.WriteAllText(fileName, json);
            }
            catch (Exception ex)
            {
                logger.Log($"Exception occurred: {ex}");
            }
        }

        private static string ConfigFileName => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "AiImageHelper.config");
    }
}
