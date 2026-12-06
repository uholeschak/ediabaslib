namespace BMW.Rheingold.Measurement.Common
{
    public struct ChannelData
    {
        public int ChannelNumber;

        public MeasuringCoupling? Coupling;

        public EnumLowPassFilter Filter;

        public MeasuringFunction? Function;

        public string Range;

        public MeasuringSensor Sensor;

        public Probes? Probe;

        public TriggerSlopeImib Slope;
    }
}
