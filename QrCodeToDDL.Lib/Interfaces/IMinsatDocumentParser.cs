using System.Xml.Linq;
using QrCodeToDDL.Lib.Models;

namespace QrCodeToDDL.Lib.Interfaces
{
    public interface IQrCodeDocumentParser
    {
        bool CanParse(XElement root);
        ItemTransaction Parse(string xml);
        string ParseFromDdl(ItemTransaction transaction);
    }
}