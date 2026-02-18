# QrCodeToDDL

A .NET 6 console application and library for parsing Portuguese AT QR code strings and converting them into DDL-compatible JSON objects.

## Features
- Parses QR code strings from Portuguese invoices/receipts.
- Maps QR code fields to a structured data model (`ItemTransaction`).
- Outputs the result as formatted JSON.
- Extensible library for integration into other .NET projects.

## Project Structure
- `QrCodeToDDL.Console`: Console application for interactive QR code parsing.
- `QrCodeToDDL.Lib`: Class library containing models and the QR code parser logic.

## Usage
1. **Build the solution** using Visual Studio or `dotnet build`.
2. **Run the console app**:
   ```sh
   dotnet run --project QrCodeToDDL.Console
   ```
3. **Paste a QR code string** when prompted. The app will parse and display the corresponding DDL JSON output.

## Example
```
=== QrCode -> DDL Parser ===
Paste the QR code string below (or type 'exit' to quit):
A:123456789*B:987654321*F:20240101*G:FT 1/1*H:ATCUD123*

--- DDL JSON Output ---
{
  "SupplierParty": {
    "FederalTaxID": "123456789"
  },
  "Party": {
    "FederalTaxID": "987654321"
  },
  "CreateDate": "2024-01-01T00:00:00",
  "ContractReferenceNumber": "FT 1/1",
  "ATCUD": "ATCUD123"
}
```

## Library Integration
You can use the parser in your own .NET projects:
```csharp
using QrCodeToDDL.Lib.Parsers;
var item = QrCodeParser.Parse(qrCodeString);
```

## Requirements
- .NET 6 SDK

## License
MIT License