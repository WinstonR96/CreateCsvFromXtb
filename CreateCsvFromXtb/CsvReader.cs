using System.Globalization;

namespace CreateCsvFromXtb
{
    public static class CsvReader
    {
        private static readonly CultureInfo CommaDecimalCulture = new("es-ES"); // Soporta "-49,55"

        public static List<XtbTransactionRow> Leer(string rutaCsv)
        {
            var filas = new List<XtbTransactionRow>();

            using var reader = new StreamReader(rutaCsv);
            string? linea = reader.ReadLine(); // Saltar encabezado

            if (linea is null)
                return filas;

            int numeroLinea = 1;
            while ((linea = reader.ReadLine()) is not null)
            {
                numeroLinea++;
                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                string[] partes = linea.Split(';');
                if (partes.Length < 8)
                    throw new FormatException($"Línea {numeroLinea} inválida: se esperaban 8 columnas y se encontraron {partes.Length}.");

                DateTime tiempo = DateTime.ParseExact(
                    partes[4].Trim(),
                    "yyyy-MM-dd HH:mm:ss",
                    CultureInfo.InvariantCulture);

                decimal monto = decimal.Parse(
                    partes[5].Trim(),
                    NumberStyles.Number | NumberStyles.AllowLeadingSign,
                    CommaDecimalCulture);

                long id = long.Parse(partes[6].Trim(), CultureInfo.InvariantCulture);

                filas.Add(new XtbTransactionRow
                {
                    Type = partes[0].Trim(),
                    Instrument = partes[1].Trim(),
                    Ticker = partes[2].Trim(),
                    Category = partes[3].Trim(),
                    Time = tiempo,
                    Amount = monto,
                    Id = id,
                    Comment = partes[7].Trim()
                });
            }

            return filas;
        }
    }
}
