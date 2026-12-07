using System.Threading.Tasks;
using PsdzClient;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Measurement;
using BMW.Rheingold.Measurement.Common.Contract;

namespace BMW.Rheingold.Measurement.Common
{
    public interface IStartMeasurementService
    {
        IDeviceImib Device { get; }

        bool IsConnectedToImib { get; }

        bool IsExistMeasurementPageAndIsMinimized { get; }

        bool IsFreeMeasurementAllowed { get; }

        IStiManager StiManager { get; }

        bool CheckConnectionToImibInServiceDialog(MeasuringFunction measuringType = MeasuringFunction.None);

        bool CheckImibConnection(IProgressMonitor progressMonitor);

        void FinishMeasurement(CallingSource callingSource);

        void InitQuickCommandMeasuringType(MeasuringFunction measuringType);

        void LoadLastSettings();

        void NavigateBack();

        void SaveLastSettings(MeasurementTab lastSelectedMeasurementTab);

        Task<bool> Start(IProgressMonitor current, CallingSource callingSource);
    }
}
