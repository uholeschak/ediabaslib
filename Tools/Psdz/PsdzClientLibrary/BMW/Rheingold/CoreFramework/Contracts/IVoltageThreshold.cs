using BMW.Rheingold.CoreFramework.Enums;

namespace BMW.Rheingold.CoreFramework.Contracts
{
    public interface IVoltageThreshold
    {
        double MinError { get; }

        double MinWarning { get; }

        double MaxWarning { get; }

        double MaxError { get; }

        BatteryEnum BatteryType { get; }
    }
}