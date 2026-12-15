using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace BMW.Rheingold.CoreFramework.OSS
{
    [Serializable]
    [GeneratedCode("svcutil", "3.0.4506.2152")]
    [XmlType(Namespace = "http://integration.service.osb.iap.bmw.com/v1/")]
    public enum Brand
    {
        BMW,
        Mini,
        RollsRoyce,
        [XmlEnum("BMW Motorcycle")]
        BMWMotorcycle,
        C1,
        [XmlEnum("BMW i")]
        BMWi,
        MultiMake
    }
}
