using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [XmlType(AnonymousType = true)]
    public enum CurrentContextTypeVehicleBnGeneration
    {
        PREBN2000,
        BN2000,
        BN2020,
        BN2020_BN2000,
        UNKNOWN
    }
}
