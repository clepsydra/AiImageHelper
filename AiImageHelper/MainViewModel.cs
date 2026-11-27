using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Text;
using System.Windows.Input;
using System.Windows.Navigation;
using AiImageHelper.Config;
using OpenAI.Chat;

namespace AiImageHelper
{
    public class MainViewModel : ViewModelBase
    {
        private CancellationTokenSource? cancellationTokenSource;


        private IReadOnlyList<string> imageAnalysisMessages;

        public MainViewModel(Action bringToTop)
        {
            this.bringToTop = bringToTop;
            Task.Run(HandleStayOnTop);

            imageAnalysisMessages = PredefinedMessages.GetAllAnalysingImageMessages();
        }

        internal async Task Initialize()
        {
            if (string.IsNullOrEmpty(ConfigProvider.ApiKey))
            {
                var configDialog = new ConfigDialog();
                configDialog.ShowDialog();
            }

            Text = "Initialisiere...";
            await Speaker.Initialize();

            await AiAccessor.Initialize(HandleErrors);

            await Speaker.Say(PredefinedMessages.Start);

            Text = "Warte auf Leertaste.";
        }

        internal async Task OpenConfiguration()
        {
            Text = "Configure...";
            bool previousStayOnTop = this.StayOnTop;
            this.StayOnTop = false;
            var configDialog = new ConfigDialog();
            var result = configDialog.ShowDialog();
            Text = string.Empty;
            if (result != true)
            {
                this.StayOnTop = previousStayOnTop;
                return;
            }

            this.StayOnTop = previousStayOnTop;

            await Speaker.Initialize();
            await AiAccessor.Initialize(HandleErrors);
        }

        private async Task HandleErrors(string message)
        {
            Text = $"Fehler: {message}";
            await Speaker.Say(PredefinedMessages.Error);
        }

        internal async Task KeyPressed(KeyEventArgs e)
        {
            try
            {
                if (e.Key != Key.Space)
                {
                    return;
                }

                if (cancellationTokenSource != null)
                {
                    cancellationTokenSource.Cancel();
                    return;
                }

                Text = "Bild aufnehmen...";

                var imageBytes = await Task.Run(() => ImageCapture.CaptureImage());

                string? qrCodeText = QrCodeReader.ReadQrCode(imageBytes);
                if (qrCodeText != null)
                {
                    Text = "Ein QR Code!";
                    await HandleQrCode(qrCodeText);
                    return;
                }

                Text = "Bild analysieren...";
                string textToSay = imageAnalysisMessages[Random.Shared.Next(0, imageAnalysisMessages.Count)];
                await Speaker.Say(textToSay, true);

                BinaryData imageData = BinaryData.FromBytes(imageBytes);

                var message = new UserChatMessage(
                        ChatMessageContentPart.CreateTextPart(@"Wenn auf dem Bild jemand einen Gegenstand in die Kamera hält, dann fasse in einem Satz zusammen, worum es sich bei dem Gegenstand handelt.
Es muss dann nicht erwähnt werden, dass es z.B. eine Hand ist, die den Gegenstand hält.

Wenn das Bild ein Dokument zeigt, dann fasse in einem Satz zusammen, um was es sich bei den Dokument handelt.

Wenn keine der Möglichkeiten zutrifft fasse in einem Satz den Inhalt des Bildes zusammen."),
                        ChatMessageContentPart.CreateImagePart(imageData, "image/png"));

                List<ChatMessage> chatHistory = [];
                chatHistory.Add(message);

                var result = await AiAccessor.AskAi(chatHistory);

                Text = $"Bild analysiert: {result}";
                await Speaker.Say(result);

                Text = string.Empty;
            }
            catch(Exception ex)
            {
                Text = $"Fehler: {ex.Message}";
                await Speaker.Say(PredefinedMessages.Error);
            }
        }

        private async Task HandleQrCode(string qrCodeText)
        {
            if (qrCodeText.StartsWith("@Play:", StringComparison.OrdinalIgnoreCase))
            {
                await Speaker.Say(PredefinedMessages.PlayQrCode, true);
                Text = "Spiele ab...";
                await this.Play(qrCodeText.Substring(6));
                Text = string.Empty;
                return;
            }

            await Speaker.Say($"Der QR Code enthält: {qrCodeText}", true);
            Text = "QR Code mit Text";
            return;
        }


        private async Task Play(string fileName)
        {
            fileName = Environment.ExpandEnvironmentVariables(fileName.Trim());

            if (!File.Exists(fileName))
            {
                await Speaker.Say($"Datei {fileName} nicht gefunden.", false);
                return;
            }

            this.cancellationTokenSource = new CancellationTokenSource();
            try
            {
                (bool cancelled, long streamPosition) = await AudioTools.PlayAudioFile(fileName, cancellationTokenSource.Token);
                if (cancelled)
                {
                    await Speaker.Say(PredefinedMessages.Cancel, true);
                }
            }
            catch (Exception ex)
            {
                // Ignore
            }
            finally
            {
                cancellationTokenSource.Dispose();
                cancellationTokenSource = null;
            }
        }

        internal void ChangeKeepOnTop()
        {
            StayOnTop = !StayOnTop;
        }

        private string text = string.Empty;

        public string Text
        {
            get => text;
            set
            {
                text = value;
                OnPropertyChanged();
            }
        }

        private bool stayOnTop = true;
        private readonly Action bringToTop;

        public bool StayOnTop
        {
            get => stayOnTop;
            set
            {
                stayOnTop = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(this.TopMostText));
            }
        }

        public string TopMostText => "Im Vordergrund halten: " + (StayOnTop ? "AKTIV" : "NICHT AKTIV");

        private async void HandleStayOnTop()
        {
            while (true)
            {
                if (this.StayOnTop)
                {
                    bringToTop();
                }

                await Task.Delay(2000);
            }
        }
    }
}
