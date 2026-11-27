using System;
using System.Collections.Generic;
using System.Data;
using System.Formats.Asn1;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using AiImageHelper.Config;
using NAudio.Wave;
using OpenAI.Audio;
using static System.Net.Mime.MediaTypeNames;

namespace AiImageHelper
{
    internal class Speaker
    {
        private static Dictionary<string, byte[]> cachedOutput = [];

        //private static Dictionary<string, string> prestored = new()
        //{
        //    ["Start"] = "AI Image Helper gestartet. Drücke die Leertaste um ein Bild aufzunehmen.",
        //    ["Cancel"] = "Abgebrochen",
        //    ["PlayQrCode"] = "Der QR Code enthält etwas zu hören. Drücke die Leertaste wenn Du abbrechen möchest. Gleich geht's los!",
        //    ["Wait"] = "Einen Augenblick.",
        //    ["MissingOpenAiKey"] = "In den Einstellungen fehlt der Open AI Api Key.",
        //    ["Error"] = "Ein Fehler ist aufgetreten",

        //    ["AnalysingPicture"] = "Bild wird analysiert...",
        //    ["AMoment"] = "Einen Moment, ich schaue mir das Bild genau an.",
        //    ["DetailsImBildWerdenErkannt"] = "Details im Bild werden erkannt...",
        //    ["InhalteDesBildesWerdenAusgewertet"] = "Inhalte des Bildes werden ausgewertet.",
        //    ["BildanalyseLaeuft"] = "Bildanalyse läuft – gleich geht es weiter.",
        //    ["IchPruefe"] = "Ich prüfe gerade, was auf dem Bild zu sehen ist.",
        //    ["BildWirdVerarbeitet"] = "Bild wird verarbeitet und analysiert...",
        //    ["KurzGedult"] = "Kurz Geduld, die Bildauswertung läuft.",
        //    ["ObjekteImBild"] = "Objekte im Bild werden erfasst...",
        //    ["BildWithUntersucht"] = "Bild wird untersucht..."
        //};

        public static async Task Initialize()
        {
            if (!Directory.Exists(AudioDirectory))
            {
                Directory.CreateDirectory(AudioDirectory);
            }

            var prestored = PredefinedMessages.GetAllPredefinedTexts();

            foreach (var key in prestored.Keys)
            {
                string text = prestored[key];
                string fileName = GetFileName(key);

                byte[] mp3Bytes;
                if (File.Exists(fileName))
                {
                    mp3Bytes = File.ReadAllBytes(fileName);                    
                }
                else
                {
                    mp3Bytes = await TextToSpeechAsMp3(text);
                    File.WriteAllBytes(fileName, mp3Bytes);
                }
                
                cachedOutput[text] = mp3Bytes;
            }
        }

        private static GeneratedSpeechVoice generatedSpeechVoice = GeneratedSpeechVoice.Shimmer;

        public async static Task Say(string text, bool cache = true)
        {
            if (!cachedOutput.TryGetValue(text, out var bytes))
            {
                //var client = new OpenAI.OpenAIClient(ConfigProvider.ApiKey);
                //string modelId = "gpt-4o-mini-tts";
                //var audioClient = client.GetAudioClient(modelId);

                //var options = new SpeechGenerationOptions
                //{
                //    ResponseFormat = "mp3",
                //};

                //var result = await audioClient.GenerateSpeechAsync(text, generatedSpeechVoice, options);
                bytes = await TextToSpeechAsMp3(text);

                if (cache)
                {
                    cachedOutput[text] = bytes;
                }
            }

            using MemoryStream stream = new MemoryStream(bytes);
            var reader = new Mp3FileReader(stream);
            var waveOut = new WaveOut();
            waveOut.Init(reader);
            waveOut.Play();

            while (waveOut.PlaybackState == PlaybackState.Playing)
            {
                await Task.Delay(100);
            }
        }

        private async static Task<byte[]> TextToSpeechAsMp3(string text)
        {
            var client = new OpenAI.OpenAIClient(ConfigProvider.ApiKey);
            string modelId = "gpt-4o-mini-tts";
            var audioClient = client.GetAudioClient(modelId);

            var options = new SpeechGenerationOptions
            {
                ResponseFormat = "mp3",
            };

            var result = await audioClient.GenerateSpeechAsync(text, generatedSpeechVoice, options);
            var bytes = result.Value.ToArray();
            return bytes;
        }

        private static string GetFileName(string text)
        {
            
            string fileName = Path.Combine(AudioDirectory, text + ".mp3");
            return fileName;
        }

        private static string AudioDirectory => Path.Combine(Environment.CurrentDirectory, "Audio");

    }
}
