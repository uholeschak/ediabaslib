using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;
using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Contracts.Programming
{
    public interface ITherapyPlanEntry : ITherapyPlanEntryData, INotifyPropertyChanged
    {
        ITherapyPlanEntryData Data { get; }

        bool IsExecutable { get; }

        IList<ISwiAction> SwiActionList { get; }

        InfoObject ServiceFunction { get; }

        bool IsEscalationRequired { get; }

        IList<IStateResultObject> StateResultList { get; set; }

        string ToLog();

        bool Like(ITherapyPlanEntry entry);
    }
}
