using Newtonsoft.Json;
using QrCodeToDDL.Lib.Parsers;

namespace QrCodeToDDL.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            var serializeOptions = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            while (true)
            {
                System.Console.Clear();
                System.Console.WriteLine("=== QrCode -> DDL Parser ===");
                System.Console.WriteLine("Paste the QR code string below (or type 'exit' to quit):");
                var qrString = System.Console.ReadLine();
                if (string.Equals(qrString, "exit", StringComparison.OrdinalIgnoreCase))
                    break;

                try
                {
                    var itemTransaction = QrCodeParser.Parse(qrString);
                    var json = JsonConvert.SerializeObject(itemTransaction, Formatting.Indented, serializeOptions);
                    System.Console.WriteLine("\n--- DDL JSON Output ---");
                    System.Console.WriteLine(json);
                }
                catch (Exception ex)
                {
                    System.Console.WriteLine($"Error: {ex.Message}");
                }

                System.Console.WriteLine("\nPress Enter to continue...");
                System.Console.ReadLine();
            }
        }
    }
}
