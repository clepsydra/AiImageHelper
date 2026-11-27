using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using System.Text.RegularExpressions;
using Emgu.CV;
using Emgu.CV.CvEnum;
using Emgu.CV.Util;

namespace AiImageHelper
{
    internal class QrCodeReader
    {
        public static string? ReadQrCode(byte[] pngBytes)
        {
            using Mat decodedMat = new Mat();
            CvInvoke.Imdecode(pngBytes, ImreadModes.AnyColor, decodedMat);

            if (decodedMat.IsEmpty || decodedMat.Width <= 0 || decodedMat.Height <= 0)
                return null;

            // Optional: Graustufenbild erzeugen (falls benötigt)
            using Mat grayFrame = new Mat();
            CvInvoke.CvtColor(decodedMat, grayFrame, ColorConversion.Bgr2Gray);

            // 2. QR-Code erkennen und dekodieren
            using VectorOfPointF corners = new VectorOfPointF();
            var qrCodeDetector = new QRCodeDetector();
            bool detected = qrCodeDetector.Detect(decodedMat, corners);

            if (!detected || corners.Size == 0)
            {
                // In einer Schleife: continue; bzw. in einer Methode: return;
                return null;
            }

            string textContent = qrCodeDetector.Decode(decodedMat, corners);

            return textContent;
        }
    }
}
