using System;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class CCM : ICCM, IHideObjectMembers
    {
        public double Timestamp { get; private set; }

        public string Description { get; private set; }

        public double Mileage { get; private set; }

        public long Code { get; private set; }

        public string Longtext { get; private set; }

        public string Cause { get; private set; }

        public string SGVariante { get; set; }

        public int Timestamp_NS { get; private set; }

        public int Occurence { get; private set; }

        public int PWF_STATE { get; private set; }

        public string Diag_Addr_Sender_Hex { get; private set; }

        public IEnumerable<IFault> SpecifiedExistingFaultsCausingThisCcm { get; private set; }

        public CCM(CheckControlMessage ccm, IEnumerable<IFault> causingFaults)
        {
            Timestamp = ccm.Timestamp;
            Timestamp_NS = ccm.Timestamp_NS;
            Occurence = ccm.Occurence;
            PWF_STATE = ccm.PWF_STATE;
            Description = ccm.Title;
            Mileage = ccm.Mileage;
            Code = ccm.Id;
            Cause = ccm.Cause;
            Longtext = ccm.Longtext;
            SGVariante = ccm.SGVariante;
            Diag_Addr_Sender_Hex = ccm.Diag_Addr_Sender_Hex;
            SpecifiedExistingFaultsCausingThisCcm = causingFaults;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
