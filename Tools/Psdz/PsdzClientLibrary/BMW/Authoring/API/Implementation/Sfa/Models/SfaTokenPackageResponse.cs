using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.Collections.Generic;

namespace BMW.Authoring.API.Implementation.Sfa.Models
{
    public class SfaTokenPackageResponse : BoolResultObject, ISfaTokenPackageResponse, IBoolResultObject
    {
        public string VIN17 { get; set; }

        public string TokenPackageReference { get; set; }

        public SfaOverAllStatus Status { get; set; }

        public List<SfaToken> TokenPackage { get; set; }

        public int MessageFormatVersion { get; set; }

        public DateTime Date { get; set; }
    }
}
