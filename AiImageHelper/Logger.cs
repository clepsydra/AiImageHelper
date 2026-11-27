using System;
using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Runtime.CompilerServices;
using System.Text;

namespace AiImageHelper
{
    internal class Logger<T> : ILogger
    {
        public Logger()
        {
            var type = typeof(T);
            typeName = type.FullName;
        }

        private string? typeName;

        public void Log(string message, [CallerMemberName] string caller = "")
        {
            string fullMessage = $"{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.ff")} [${typeName}][${caller}] {message}";
            AddToLog?.Invoke(fullMessage);
        }

        static Action<string>? AddToLog{ get; set; }
    }

    public interface ILogger
    {
        void Log(string message, [CallerMemberName] string caller = "");
    }
}
