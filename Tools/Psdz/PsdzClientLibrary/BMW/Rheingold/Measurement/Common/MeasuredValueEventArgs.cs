using System;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class MeasuredValueEventArgs : EventArgs
    {
        [DataMember]
        public MeasuringRangeStatus RangeStatus { get; set; }

        [DataMember]
        public int Channel { get; set; }

        public MeasuredValueEventArgs(MeasuringRangeStatus status, int channel)
        {
            RangeStatus = status;
            Channel = channel;
        }
    }
}
