using System;
using System.IO;
using System.Text;

namespace INTG_FIRE_PANEL_AVENAR.Infrastructure
{
    /// <summary>
    /// Envuelve la salida de la consola y antepone la fecha y hora a cada línea en el momento en que
    /// empieza a escribirse. Así todos los Console.WriteLine de la aplicación quedan con timestamp
    /// sin cambiar cada llamada.
    /// </summary>
    internal class TimestampedConsoleWriter : TextWriter
    {
        private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss.fff";

        private readonly TextWriter _inner;
        private readonly object     _lock = new object();
        private bool                _atLineStart = true;

        private TimestampedConsoleWriter(TextWriter inner)
        {
            _inner = inner;
        }

        public override Encoding Encoding => _inner.Encoding;

        /// <summary>Reemplaza la salida estándar de la consola por una con timestamp.</summary>
        public static void Install()
        {
            Console.SetOut(new TimestampedConsoleWriter(Console.Out));
        }

        public override void Write(char value) => WriteText(value.ToString());

        public override void Write(string value) => WriteText(value);

        public override void Write(char[] buffer, int index, int count) => WriteText(new string(buffer, index, count));

        public override void Flush() => _inner.Flush();

        private void WriteText(string text)
        {
            if (string.IsNullOrEmpty(text)) return;

            lock (_lock)
            {
                foreach (var c in text)
                    WriteCharWithTimestamp(c);
                _inner.Flush();
            }
        }

        // La hora se escribe al llegar el primer carácter de cada línea, no al terminarla.
        private void WriteCharWithTimestamp(char c)
        {
            if (_atLineStart && c != '\r' && c != '\n')
            {
                _inner.Write(BuildTimestampPrefix());
                _atLineStart = false;
            }

            _inner.Write(c);

            if (c == '\n')
                _atLineStart = true;
        }

        private static string BuildTimestampPrefix() =>
            $"[{DateTime.Now.ToString(TimestampFormat)}] ";
    }
}
