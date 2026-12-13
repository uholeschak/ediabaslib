using BMW.ISPI.TRIC.ISTA.Common.Session;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.CoreFramework.Interaction;
using BMW.Rheingold.CoreFramework.Interaction.Models;
using BMW.Rheingold.Measurement.Common;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using BMW.ISPI.IstaOperation.Contract.Document;
using BMW.ISPI.IstaOperation.Contract.States;
using BMW.ISPI.IstaServices.Contract.PUK.Data;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.CoreFramework.Navigation;

namespace BMW.ISPI.IstaOperation.Contract
{
    public interface IIstaOperationDataContext : INotifyPropertyChanged
    {
        SessionInfo SessionInfo { get; }

        IDocumentDataContextModel DocumentDataContextModel { get; }

        bool IsImibConnected { get; }

        bool IsConnectionManangerShown { get; }

        bool IsProblemHandlingTraceRunning { get; }

        bool IsQDMModeEnabled { get; set; }

        bool IsQDMDataContext { get; set; }

        IProgrammingSessionData ProgrammingSessionDataContext { get; }

        IVehicle VecInfo { get; }

        IIstaOperationState OperationState { get; }

        bool IsBitsQueueFull { get; set; }

        IInteractionDataContext InteractionDataContext { get; }

        IInteractionProgressModel InteractionModelBackground { get; }

        IIstaNavigationDataContext NavigationDataContext { get; }

        IEnumerable<IModule> ActiveModules { get; }

        ObservableCollection<ServiceConsultingModel> ServiceConsultings { get; }

        IModule CurrentExecutingModule { get; }

        MeasurementState MeasurementState { get; }

        ITreeSearchResults TreeSearchResults { get; }

        CommonMeasurementData CommonMeasurementData { get; }

        StiModel StiModel { get; }

        DmmModel DmmModel { get; }

        DsoModel DsoModel { get; }

        TestAutomationData TestAutomationData { get; set; }

        bool TestPlanUpdateTrigger { get; set; }
    }
}
