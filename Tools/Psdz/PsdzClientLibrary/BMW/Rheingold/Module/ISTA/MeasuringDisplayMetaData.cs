using System;

namespace BMW.Rheingold.Module.ISTA
{
    internal class MeasuringDisplayMetaData
    {
        private MeasuringDisplayData content;

        private DateTime timeOfRegistration;

        public DateTime TimeOfRegistration => timeOfRegistration;

        public MeasuringDisplayData Content => content;

        public MeasuringDisplayMetaData(MeasuringDisplayData data)
        {
            content = new MeasuringDisplayData(data.Id, data.GraphTextContent, data.GraphTextList, data.Min, data.Max, data.MinLimit, data.MaxLimit, data.Value, data.Unit, data.AmountOfDigitsAfterCommata);
            timeOfRegistration = DateTime.Now;
        }
    }
}
