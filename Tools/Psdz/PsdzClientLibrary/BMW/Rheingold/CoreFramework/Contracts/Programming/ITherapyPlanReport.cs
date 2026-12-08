using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Contracts.Programming
{
    public interface ITherapyPlanReport : INotifyPropertyChanged
    {
        string CurrentContextId { get; set; }

        string TargetContextId { get; set; }

        string FinalContextId { get; set; }

        string Fa { get; }

        IList<string> FaElementAdded { get; }

        IList<string> FaElementRemoved { get; }

        ObservableCollection<ITherapyPlanItem> ItemsReport { get; }

        IEnumerable<ITherapyPlanEntry> Entries { get; }

        string IntegrationLevelTarget { get; }

        string IntegrationLevelActual { get; }

        IList<string> ExecutedTal { get; }

        DateTime? TalExecutionStartTime { get; set; }

        DateTime? TalExecutionEndTime { get; set; }

        IList<ISwtApplicationReport> SwtApplicationBeforeTalExecution { get; set; }

        IList<ISwtApplicationReport> SwtApplicationAfterTalExecution { get; set; }

        TypeOfTherapyPlan? Type { get; set; }

        void Start(string iLevel, string faCurrent);

        void AddEntry(ITherapyPlanEntry entry);

        void ClearEntries();
    }
}
