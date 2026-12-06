using BMW.Rheingold.CoreFramework;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Module.ISTA
{
    [DataContract]
    public struct CntData
    {
        [DataMember]
        public float DutyCycle;

        [DataMember]
        public bool Error;

        [DataMember]
        public float Frequency;

        [DataMember]
        public uint NegativeEdgeCount;

        [DataMember]
        public float Period;

        [DataMember]
        public uint PositiveEdgeCount;

        [DataMember]
        public uint ValueCount;

        [DataMember]
        public float[] Values;

        public CntData(IDictionary<string, object> cntData)
        {
            DutyCycle = (float)cntData["/Result/DutyCycle"];
            Frequency = (float)cntData["/Result/Frequency"];
            Period = (float)cntData["/Result/Period"];
            ValueCount = (uint)cntData["/Result/ValueCount"];
            Values = (float[])cntData["/Result/Values"];
            PositiveEdgeCount = (uint)cntData["/Result/PositiveEdgeCount"];
            NegativeEdgeCount = (uint)cntData["/Result/NegativeEdgeCount"];
            Error = (bool)cntData["/Result/ERROR"];
        }

        public void Fill(ref ParameterContainer parameter)
        {
            parameter.setParameter("ERROR", Error);
            parameter.setParameter("DutyCycle", DutyCycle);
            parameter.setParameter("Frequency", Frequency);
            parameter.setParameter("Period", Period);
            parameter.setParameter("NegativeEdgeCount", NegativeEdgeCount);
            parameter.setParameter("PositiveEdgeCount", PositiveEdgeCount);
            parameter.setParameter("ValueCount", ValueCount);
            parameter.setParameter("Values", Values);
        }

        public string ToString(string resultName)
        {
            string result = string.Empty;
            switch (resultName)
            {
                case "DutyCycle":
                    result = DutyCycle.ToString(CultureInfo.InvariantCulture);
                    break;
                case "PositiveEdgeCount":
                    result = PositiveEdgeCount.ToString(CultureInfo.InvariantCulture);
                    break;
                case "NegativeEdgeCount":
                    result = NegativeEdgeCount.ToString(CultureInfo.InvariantCulture);
                    break;
                case "Frequency":
                    result = Frequency.ToString(CultureInfo.InvariantCulture);
                    break;
                case "Period":
                    result = Period.ToString(CultureInfo.InvariantCulture);
                    break;
                case "Values":
                case "ValueCount":
                    result = Values.ToString();
                    break;
            }
            return result;
        }
    }
}
