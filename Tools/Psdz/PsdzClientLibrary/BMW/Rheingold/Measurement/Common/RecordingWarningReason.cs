using System;

namespace BMW.Rheingold.Measurement.Common
{
    [Flags]
    public enum RecordingWarningReason
    {
        None = 0,
        IsidPower = 1,
        ImibPower = 2,
        WeainaFlag = 4
    }
}
