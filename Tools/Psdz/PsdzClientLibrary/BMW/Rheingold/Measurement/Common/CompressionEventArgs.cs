using System;
using BMW.Rheingold.CoreFramework;
using System.Runtime.Serialization;

namespace BMW.Rheingold.Measurement.Common
{
    [DataContract]
    public class CompressionEventArgs
    {
        [DataMember]
        public CompressionStatusFlag Status { get; private set; }

        [DataMember]
        public TimeSpan RemainingTime { get; private set; }

        public CompressionEventArgs(CompressionStatusFlag status, TimeSpan remainingTime)
        {
            Status = status;
            RemainingTime = remainingTime;
        }

        public CompressionEventArgs(GenericDeviceStatus status)
        {
            Status = CompressionStatusFlag.Invalid;
            RemainingTime = default(TimeSpan);
            if (status == null || status.AnswerStatus == null)
            {
                Log.Error("CompressionEventArgs.CompressionEventArgs()", "Status is null.");
                return;
            }
            string[] array = status.AnswerStatus.Split(',');
            if (array.Length != 2)
            {
                object[] args = array;
                Log.Error("CompressionEventArgs.CompressionEventArgs()", "Invalid answer. String doesn't contains 2 propertys.", args);
                return;
            }
            try
            {
                string value = array[0].TrimStart('e');
                Status = (CompressionStatusFlag)Enum.Parse(typeof(CompressionStatusFlag), value);
                RemainingTime = TimeSpan.Parse(array[1]);
            }
            catch (Exception exception)
            {
                Log.ErrorException("CompressionEventArgs.CompressionEventArgs()", exception);
            }
        }

        public override bool Equals(object obj)
        {
            if (obj is CompressionEventArgs e)
            {
                if (Status == e.Status)
                {
                    return RemainingTime == e.RemainingTime;
                }
                return false;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        public override string ToString()
        {
            return Status.ToString() + RemainingTime.ToString();
        }
    }
}
