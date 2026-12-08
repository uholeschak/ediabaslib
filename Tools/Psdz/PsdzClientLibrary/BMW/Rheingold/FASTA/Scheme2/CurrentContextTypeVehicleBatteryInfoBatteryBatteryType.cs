using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [XmlType(AnonymousType = true)]
    public enum CurrentContextTypeVehicleBatteryInfoBatteryBatteryType
    {
        UnknownBatteryType,
        Battery12V,
        Battery48V,
        [XmlEnum("Battery12V/48V")]
        Battery12V48V,
        BatteryHv
    }
}
