namespace CreateCsvFromXtb
{
    public class XtbTransactionRow
    {
        public string Type { get; set; } = string.Empty;
        public string Instrument { get; set; } = string.Empty;
        public string Ticker { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public DateTime Time { get; set; }
        public decimal Amount { get; set; }
        public long Id { get; set; }
        public string Comment { get; set; } = string.Empty;
    }
}
