using System;
using System.Globalization;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukVehicleCaseData
    {
        [DataMember]
        public string Vin17 { get; set; }

        [DataMember]
        public Guid CaseId { get; set; }

        [DataMember]
        public string CreatorOutlet { get; set; }

        [DataMember]
        public string BusinessNumber { get; set; }

        public PukVehicleCaseData(string vin17, string istaCaseId)
        {
            Vin17 = vin17;
            CaseId = new Guid(istaCaseId);
        }

        public PukVehicleCaseData(string vin17, string istaCaseId, string creatorOutlet, string businessNumber)
            : this(vin17, istaCaseId)
        {
            Vin17 = vin17;
            CaseId = new Guid(istaCaseId);
            CreatorOutlet = creatorOutlet;
            BusinessNumber = businessNumber;
        }

        public override string ToString()
        {
            return string.Format(CultureInfo.InvariantCulture, "[VIN=\"{0}\", CaseID=\"{1}\", CreatorOutlet=\"{2}\", BusinessNumber=\"{3}\"]", Vin17, CaseId, CreatorOutlet, BusinessNumber);
        }
    }
}
