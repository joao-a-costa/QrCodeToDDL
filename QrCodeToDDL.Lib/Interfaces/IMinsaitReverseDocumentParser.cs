using QrCodeToDDL.Lib.Models;
using static QrCodeToDDL.Lib.Enums.Enums;

namespace QrCodeToDDL.Lib.Interfaces
{
    public interface IQrCodeReverseDocumentParser
    {
        bool CanHandle(DocumentType documentType);
        string MapToXml(ItemTransaction transaction);
    }
}
