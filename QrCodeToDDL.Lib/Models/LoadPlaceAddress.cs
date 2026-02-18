using Newtonsoft.Json;

namespace QrCodeToDDL.Lib.Models
{
    /// <summary>
    /// Represents a load place address.
    /// </summary>
    public class LoadPlaceAddress
    {
        [JsonProperty("AddressID")]
        public double? AddressID;

        [JsonProperty("AddressKey")]
        public object AddressKey;

        [JsonProperty("PartyID")]
        public double? PartyID;

        [JsonProperty("AddressLine1")]
        public string AddressLine1;

        [JsonProperty("AddressLine2")]
        public string AddressLine2;

        [JsonProperty("PostalCode")]
        public string PostalCode;

        [JsonProperty("CountryID")]
        public string CountryID;

        [JsonProperty("CountryName")]
        public object CountryName;

        [JsonProperty("ProvinceID")]
        public object ProvinceID;

        [JsonProperty("ProvinceName")]
        public object ProvinceName;

        [JsonProperty("LocalityID")]
        public double? LocalityID;

        [JsonProperty("LocalityName")]
        public object LocalityName;

        [JsonProperty("AddressType")]
        public double? AddressType;

        [JsonProperty("SendMail")]
        public bool? SendMail;

        [JsonProperty("GLN")]
        public string GLN;

        [JsonProperty("Delivery")]
        public object Delivery;
    }


}
