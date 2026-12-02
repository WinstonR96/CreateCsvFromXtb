using System.Globalization;
using System.Reflection;
using System.Text;

namespace CreateCsvFromXtb
{
    public static class CsvExporter
    {
        public static void ExportarAArchivo<T>(IEnumerable<T> items, string rutaArchivo, char separador = ',')
        {
            string contenido = GenerarCsv(items, separador);
            File.WriteAllText(rutaArchivo, contenido, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        }

        public static string GenerarCsv<T>(IEnumerable<T> items, char separador = ',')
        {
            PropertyInfo[] propiedades = typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance);
            var sb = new StringBuilder();

            // 1. Encabezados
            sb.AppendLine(string.Join(separador, propiedades.Select(p => EscaparCampo(p.Name, separador))));

            // 2. Filas
            foreach (T item in items)
            {
                if (item is null) continue;

                var valores = propiedades.Select(prop =>
                {
                    object? valor = prop.GetValue(item);
                    string texto = FormatearValor(valor);
                    return EscaparCampo(texto, separador);
                });

                sb.AppendLine(string.Join(separador, valores));
            }

            return sb.ToString();
        }

        private static string FormatearValor(object? valor) => valor switch
        {
            null => string.Empty,
            decimal d => d.ToString(CultureInfo.InvariantCulture),
            double db => db.ToString(CultureInfo.InvariantCulture),
            float f => f.ToString(CultureInfo.InvariantCulture),
            DateTime dt => dt.ToString("yyyy-MM-ddTHH:mm:ss", CultureInfo.InvariantCulture),
            DateOnly dateOnly => dateOnly.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            _ => valor.ToString() ?? string.Empty
        };

        private static string EscaparCampo(string campo, char separador)
        {
            bool requiereComillas = campo.Contains(separador)
                                   || campo.Contains('"')
                                   || campo.Contains('\n')
                                   || campo.Contains('\r');

            if (!requiereComillas)
                return campo;

            string escapado = campo.Replace("\"", "\"\"");
            return $"\"{escapado}\"";
        }
    }
}
