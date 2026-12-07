using System.Globalization;

namespace BMW.Rheingold.Measurement.Common
{
    public struct MinMaxValue
    {
        public float Min { get; set; }

        public float Max { get; set; }

        public override string ToString()
        {
            return $"{Min.ToString(CultureInfo.InvariantCulture)};{Max.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}
