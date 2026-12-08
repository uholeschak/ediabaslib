using System;
using System.CodeDom.Compiler;
using System.Xml.Serialization;

namespace BMW.Rheingold.FASTA.Scheme2
{
    [Serializable]
    [GeneratedCode("Xsd2Code", "3.4.0.26539")]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public enum ActionresultType
    {
        SUCCESS,
        TODO,
        SKIPPED,
        WARNING,
        UNKNOWN,
        FAILURE,
        NotExecutable,
        Performed,
        Suspected,
        Canceled
    }
}
