using CreateCsvFromXtb;
using System.Globalization;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

Console.WriteLine("Creando CSV");

string rutaXtb = "C:\\Users\\winston.rodriguez\\Desktop\\Book1.csv";

List<XtbTransactionRow> transacciones = CsvReader.Leer(rutaXtb);
List<DataExport> dataExport = new List<DataExport>();

foreach (var t in transacciones)
{
    Console.WriteLine($"{t.Time:dd-MM-yyyy} | {t.Ticker} | {t.Type} | Amount: {t.Amount.ToString(CultureInfo.InvariantCulture)} | ID: {t.Id}");
    if (t.Type.ToLower().Equals("dividend"))
    {
        dataExport.Add(new DataExport
        {
            Date = t.Time.ToString("dd-MM-yyyy"),
            Code = t.Ticker,
            DataSource = "YAHOO",
            Currency = "USD",
            //Price = "0",
            Price = t.Amount.ToString(CultureInfo.InvariantCulture),
            Quantity = "1",
            Action = AccionOperacionExtensions.TryParseAccion(GetAction(t.Type), out var accion) ? accion.ToCsvValue() : "unknown",
            //Fee = GetFee(t.Amount, t.Comment),
            Fee = "0",
            Note = t.Comment
        });
    }
    else
    {
        dataExport.Add(new DataExport
        {
            Date = t.Time.ToString("dd-MM-yyyy"),
            Code = t.Ticker,
            DataSource = "YAHOO",
            Currency = "EUR",
            Price = GetPrice(t.Comment),
            //Price = t.Amount.ToString(CultureInfo.InvariantCulture),
            Quantity = GetQuantity(t.Comment), // Assuming quantity is derived from amount; adjust as needed
            Action = AccionOperacionExtensions.TryParseAccion(GetAction(t.Comment), out var accion) ? accion.ToCsvValue() : "unknown",
            Fee = GetFee(t.Amount, t.Comment),
            //Fee = "0",
            Note = t.Comment
        });
    }
    
}

string? GetAction(string Comment)
{
    string[] partes = Comment.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    var type = partes[0].ToString();
    type = type.ToLower().Equals("open") ? "buy" : type.ToLower().Equals("close") ? "sell" : type.ToLower();
    return type;
}

string GetFee(decimal amount, string comment)
{
    decimal cantidad = decimal.Parse(GetQuantity(comment), CultureInfo.InvariantCulture);
    decimal price = decimal.Parse(GetPrice(comment), CultureInfo.InvariantCulture);

    decimal fee = Math.Round(cantidad * price * 0.005m, 2, MidpointRounding.AwayFromZero);

    return fee.ToString("0.00", CultureInfo.InvariantCulture);
}

string GetQuantity(string comment)
{
    string[] partes = comment.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    string valor = partes[3].ToString();
    if(!valor.Contains('/'))
    {
        return valor;
    }
    else
    {
        string[] fraccion = valor.Split('/');
        return fraccion[0].ToString();
    }
}

string GetPrice(string comment)
{
    string[] partes = comment.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    return partes[5].ToString();
}

string rutaCsv = Path.Combine(AppContext.BaseDirectory, "data.csv");
CsvExporter.ExportarAArchivo(dataExport, rutaCsv);
Console.WriteLine($"CSV generado en: {rutaCsv}");

Console.ReadLine();
