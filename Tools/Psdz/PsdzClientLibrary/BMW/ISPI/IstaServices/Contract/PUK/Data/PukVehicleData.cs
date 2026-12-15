using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukVehicleData
    {
        [DataMember]
        public DateTime? FirstRegistration { get; set; }

        [DataMember]
        public decimal? Gwsz { get; set; }

        [DataMember]
        public string SerialGearBox7 { get; set; }

        [DataMember]
        public PukMileageUnit? GwszUnit { get; set; }

        [DataMember]
        public List<PukDiagnosisCode> DiagCodes { get; set; }

        public PukVehicleData()
        {
            DiagCodes = new List<PukDiagnosisCode>();
        }
    }
}
