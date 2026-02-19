using QrCodeToDDL.Lib.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace QrCodeToDDL.Lib.Parsers
{
    /// <summary>
    /// Parses Portuguese AT QR code strings and maps them to ItemTransaction models.
    /// All fields are read; those without a model match are left as comments for future use.
    /// </summary>
    public static class QrCodeParser
    {
        /// <summary>
        /// Parses a Portuguese QR code string and maps it to an ItemTransaction.
        /// </summary>
        /// <param name="qrCodeString">The QR code string (fields separated by '*', key:value pairs).</param>
        /// <returns>ItemTransaction model with mapped fields.</returns>
        public static ItemTransaction Parse(string qrCodeString)
        {
            if (string.IsNullOrWhiteSpace(qrCodeString))
                throw new ArgumentException("QR code string is null or empty.");

            var fields = qrCodeString.Split(new[] { '*' }, StringSplitOptions.RemoveEmptyEntries)
                .Select(f => f.Split(new[] { ':' }, 2))
                .Where(parts => parts.Length == 2)
                .ToDictionary(parts => parts[0], parts => parts[1]);

            var item = new ItemTransaction();

            // --- Parties ---
            if (fields.TryGetValue("A", out var nifEmitente))
                item.PartyFederalTaxID = nifEmitente;
            //if (fields.TryGetValue("B", out var nifAdquirente))
            //    item.Party = new Party { FederalTaxID = nifAdquirente };
            if (fields.TryGetValue("C", out var paisAdquirente))
            {
                if (item.Party == null) item.Party = new Party();
                item.Party.CountryID = paisAdquirente;
            }

            //// --- Document info ---
            //if (fields.TryGetValue("D", out var tipoDoc))
            //    item.TransDocument = tipoDoc; // or DocumentType if you have it
            //if (fields.TryGetValue("E", out var estadoDoc))
            //    item.TransStatus = ParseDouble(estadoDoc); // Consider mapping to string if needed

            if (fields.TryGetValue("F", out var dataDoc) && DateTime.TryParseExact(dataDoc, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                item.CreateDate = dt;
            if (fields.TryGetValue("G", out var docId))
                item.ContractReferenceNumber = docId;
            if (fields.TryGetValue("H", out var atcud))
                item.ATCUD = atcud;

            // --- Fiscal region fields (I*, J*, K*) ---
            //var taxes = new List<TaxValue>();
            //void AddTax(string prefix, string region)
            //{
            //    double ParseField(string code)
            //        => fields.TryGetValue(code, out var v) && double.TryParse(v, NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? d : 0.0;
            //    // Reduced
            //    if (fields.ContainsKey(prefix + "3") || fields.ContainsKey(prefix + "4"))
            //    {
            //        taxes.Add(new TaxValue {
            //            TaxGroupId = region,
            //            TaxCode = "RED",
            //            TotalNetChargeableAmount = ParseField(prefix + "3"),
            //            TotalTaxAmount = ParseField(prefix + "4"),

            //        });
            //    }
            //    // Intermediate
            //    if (fields.ContainsKey(prefix + "5") || fields.ContainsKey(prefix + "6"))
            //    {
            //        taxes.Add(new TaxValue {
            //            TaxGroupId = region,
            //            TaxCode = "INT",
            //            TotalNetChargeableAmount = ParseField(prefix + "5"),
            //            TotalTaxAmount = ParseField(prefix + "6")
            //        });
            //    }
            //    // Normal
            //    if (fields.ContainsKey(prefix + "7") || fields.ContainsKey(prefix + "8"))
            //    {
            //        taxes.Add(new TaxValue {
            //            TaxGroupId = region,
            //            TaxCode = "NOR",
            //            TotalNetChargeableAmount = ParseField(prefix + "7"),
            //            TotalTaxAmount = ParseField(prefix + "8")
            //        });
            //    }
            //    // Isenta
            //    if (fields.ContainsKey(prefix + "2"))
            //    {
            //        taxes.Add(new TaxValue {
            //            TaxGroupId = region,
            //            TaxCode = "ISE",
            //            TotalNetChargeableAmount = ParseField(prefix + "2"),
            //            TotalTaxAmount = 0
            //        });
            //    }
            //}
            //if (fields.TryGetValue("I1", out var i1)) AddTax("I", i1);
            //if (fields.TryGetValue("J1", out var j1)) AddTax("J", j1);
            //if (fields.TryGetValue("K1", out var k1)) AddTax("K", k1);

            //// --- Other taxes ---
            //if (fields.TryGetValue("L", out var l) && double.TryParse(l, NumberStyles.Any, CultureInfo.InvariantCulture, out var lval))
            //{
            //    taxes.Add(new TaxValue { TaxGroupId = "OUT", TaxCode = "NSNT", TotalNetChargeableAmount = lval, TotalTaxAmount = 0 });
            //}
            //if (fields.TryGetValue("M", out var m) && double.TryParse(m, NumberStyles.Any, CultureInfo.InvariantCulture, out var mval))
            //{
            //    taxes.Add(new TaxValue { TaxGroupId = "OUT", TaxCode = "IS", TotalNetChargeableAmount = mval, TotalTaxAmount = 0 });
            //}
            //item.Taxes = taxes;

            if (fields.TryGetValue("I2", out var I2) && double.TryParse(I2, NumberStyles.Any, CultureInfo.InvariantCulture, out double I2Parsed))
            {
                item.Details.Add(new Detail
                {
                    Quantity = 1,
                    UnitPrice = I2Parsed,
                    TaxCode = "ISE"
                });
            }
            if (fields.TryGetValue("I3", out var I3) && double.TryParse(I3, NumberStyles.Any, CultureInfo.InvariantCulture, out double I3Parsed))
            {
                item.Details.Add(new Detail
                {
                    Quantity = 1,
                    UnitPrice = I3Parsed,
                    TaxCode = "RED"
                });
            }
            if (fields.TryGetValue("I5", out var I5) && double.TryParse(I5, NumberStyles.Any, CultureInfo.InvariantCulture, out double I5Parsed))
            {
                item.Details.Add(new Detail
                {
                    Quantity = 1,
                    UnitPrice = I5Parsed,
                    TaxCode = "INT"
                });
            }
            if (fields.TryGetValue("I7", out var I7) && double.TryParse(I7, NumberStyles.Any, CultureInfo.InvariantCulture, out double I7Parsed))
            {
                item.Details.Add(new Detail
                {
                    Quantity = 1,
                    UnitPrice = I7Parsed,
                    TaxCode = "NOR"
                });
            }

            // --- Totals ---
            if (fields.TryGetValue("N", out var totalImpostos) && double.TryParse(totalImpostos, NumberStyles.Any, CultureInfo.InvariantCulture, out var n))
                item.TotalTaxAmount = n;
            if (fields.TryGetValue("O", out var totalDoc) && double.TryParse(totalDoc, NumberStyles.Any, CultureInfo.InvariantCulture, out var o))
                item.TotalAmount = o;
            if (fields.TryGetValue("P", out var p) && double.TryParse(p, NumberStyles.Any, CultureInfo.InvariantCulture, out var pval))
                item.TotalRetentionAmount = pval;

            // --- Hash, Cert, S ---
            if (fields.TryGetValue("Q", out var hash))
                item.QRCode = hash;
            if (fields.TryGetValue("R", out var certNum))
                item.SoftwareCertificateNumber = ParseDouble(certNum);
            if (fields.TryGetValue("S", out var s))
                item.Comments = s;

            // --- All other fields (future-proof, commented for now) ---
            // foreach (var kvp in fields)
            // {
            //     var code = kvp.Key;
            //     var value = kvp.Value;
            //     // Example: if (code == "X") item.SomeProperty = value;
            //     // If no property exists, keep as comment for future mapping
            // }

            // Helper for double parsing
            double? ParseDouble(string val)
            {
                if (double.TryParse(val, NumberStyles.Any, CultureInfo.InvariantCulture, out var d))
                    return d;
                return null;
            }

            return item;
        }
    }
}
