using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using System.Text;

namespace CreateCsvFromXtb
{
    public enum AccionOperacion
    {
        [EnumMember(Value = "fee")]
        Fee,

        [EnumMember(Value = "buy")]
        Buy,

        [EnumMember(Value = "dividend")]
        Dividend,

        [EnumMember(Value = "sell")]
        Sell
    }

    public static class AccionOperacionExtensions
    {
        public static string ToCsvValue(this AccionOperacion accion) => accion switch
        {
            AccionOperacion.Fee => "fee",
            AccionOperacion.Buy => "buy",
            AccionOperacion.Dividend => "dividend",
            AccionOperacion.Sell => "sell",
            _ => accion.ToString().ToLowerInvariant()
        };

        public static bool TryParseAccion(string? texto, out AccionOperacion accion)
        {
            switch (texto?.Trim().ToLowerInvariant())
            {
                case "fee":
                    accion = AccionOperacion.Fee;
                    return true;
                case "buy":
                    accion = AccionOperacion.Buy;
                    return true;
                case "sell":
                    accion = AccionOperacion.Sell;
                    return true;
                case "dividend":
                    accion = AccionOperacion.Dividend;
                    return true;
                default:
                    accion = default;
                    return false;
            }
        }
    }
}
