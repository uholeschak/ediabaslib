using System.Numerics;

namespace BMW.Rheingold.Measurement.Common
{
    public struct DsoMeasuringValue
    {
        public int ChannelNo;

        public float[] PhysicalData;

        public MinMaxValue[] MeasuringAreaData;

        public MeasuringRangeStatus MeasuringRangeStatus;

        public string Range;

        public uint ValueCount;

        public MeasurementModus KindOfMeasurement;

        public Clipping LowClipping { get; set; }

        public Clipping HighClipping { get; set; }

        public DsoMeasuringValue(int channelNo, float[] physicalData, MeasuringRangeStatus measuringRangeStatus, string range, uint valueCount, MeasurementModus kindOfMeasurement, Clipping lowClipping, Clipping highClipping)
        {
            this = default(DsoMeasuringValue);
            ChannelNo = channelNo;
            if (physicalData != null)
            {
                PhysicalData = new float[physicalData.Length];
                physicalData.CopyTo(PhysicalData, 0);
            }
            else
            {
                PhysicalData = new float[0];
            }
            MeasuringRangeStatus = measuringRangeStatus;
            Range = range;
            ValueCount = valueCount;
            KindOfMeasurement = kindOfMeasurement;
            LowClipping = lowClipping;
            HighClipping = highClipping;
        }

        public DsoMeasuringValue(int channelNo, float[] physicalData, MeasuringRangeStatus measuringRangeStatus, string range, uint valueCount, MeasurementModus kindOfMeasurement, Clipping lowClipping, Clipping highClipping, MinMaxValue[] measuringAreaData)
            : this(channelNo, physicalData, measuringRangeStatus, range, valueCount, kindOfMeasurement, lowClipping, highClipping)
        {
            if (measuringAreaData != null)
            {
                MeasuringAreaData = new MinMaxValue[measuringAreaData.Length];
                measuringAreaData.CopyTo(MeasuringAreaData, 0);
            }
        }
    }
}
