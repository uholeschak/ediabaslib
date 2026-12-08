using System.ComponentModel;

namespace BMW.Rheingold.CoreFramework.Contracts.Programming
{
    public interface ITherapyPlanEntryData : INotifyPropertyChanged
    {
        IEcuProgrammingInfo EcuInfo { get; }

        string Identifikator { get; }

        ITherapyPlanAction Action { get; }

        bool IsHidden { get; }

        string OriginLocalized { get; }

        TherapyPlanItemOrigin Origin { get; }

        TherapyPlanItemOrigin OriginShown { get; }

        TherapyPlanItemCategory Category { get; }
    }
}
