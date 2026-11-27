using System;
using System.Collections.Generic;
using System.Text;

namespace AiImageHelper
{
    internal class PredefinedMessages
    {
        public const string Start = "AI Image Helper gestartet. Drücke die Leertaste um ein Bild aufzunehmen.";
        public const string Cancel = "Abgebrochen";
        public const string PlayQrCode = "Der QR Code enthält etwas zu hören. Drücke die Leertaste wenn Du abbrechen möchest. Gleich geht's los!";
        public const string MissingOpenAiKey = "In den Einstellungen fehlt der Open AI Api Key.";
        public const string Error = "Ein Fehler ist aufgetreten";


        private static Dictionary<string, string> GeneralMessages = new()
        {
            ["Start"] = Start,
            ["Cancel"] = Cancel,
            ["PlayQrCode"] = PlayQrCode,
            ["MissingOpenAiKey"] = MissingOpenAiKey,
            ["Error"] = Error,
        };

        private static Dictionary<string, string> analysingImageMessages = new()
        {
            ["AnalysingPicture"] = "Bild wird analysiert...",
            ["AMoment"] = "Einen Moment, ich schaue mir das Bild genau an.",
            ["DetailsImBildWerdenErkannt"] = "Details im Bild werden erkannt...",
            ["InhalteDesBildesWerdenAusgewertet"] = "Inhalte des Bildes werden ausgewertet.",
            ["BildanalyseLaeuft"] = "Bildanalyse läuft – gleich geht es weiter.",
            ["IchPruefe"] = "Ich prüfe gerade, was auf dem Bild zu sehen ist.",
            ["BildWirdVerarbeitet"] = "Bild wird verarbeitet und analysiert...",
            ["KurzGedult"] = "Kurz Geduld, die Bildauswertung läuft.",
            ["ObjekteImBild"] = "Objekte im Bild werden erfasst...",
            ["BildWithUntersucht"] = "Bild wird untersucht..."
        };

        public static Dictionary<string, string> GetAllPredefinedTexts() => new Dictionary<string, string>(GeneralMessages.Union(analysingImageMessages));

        public static IReadOnlyList<string> GetAllAnalysingImageMessages() => [.. analysingImageMessages.Values];
    }
}
