using System.Runtime.Serialization;

namespace BMW.Rheingold.CoreFramework.Print
{
    [DataContract]
    public class PrintServiceCode
    {
        [DataMember]
        public string OperationId { get; set; }

        [DataMember]
        public string SelectedBrand { get; set; }

        [DataMember]
        public string CountryCode { get; set; }

        [DataMember]
        public string PrintTitle { get; set; }

        public PrintServiceCode(string selectedBrand, string countryCode, string printTitle, string operationId)
        {
            if (!string.IsNullOrEmpty(operationId))
            {
                OperationId = operationId;
            }
            else
            {
                OperationId = "nop";
            }
            SelectedBrand = selectedBrand;
            CountryCode = countryCode;
            PrintTitle = printTitle;
        }

        public override string ToString()
        {
            return string.Join(" - ", SelectedBrand, CountryCode, PrintTitle);
        }
    }
}
