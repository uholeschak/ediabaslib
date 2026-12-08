using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.Print;
using System;
using System.ComponentModel;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;

namespace BMW.Rheingold.CoreFramework
{
    public interface IGlobalSettingsObject
    {
        bool IsTraceEnabled { get; }

        bool IsSpringbootDebugEnabled { get; }

        bool IsInputNotificationEnabled { get; }

        EnumOrderTypePreselection BreakdownPreSelection { get; }

        EnumConfigTypes AppLanguage { get; }

        EnumVCIConnectionType AppVCIConnectionType { get; }

        UiBrand Brand { get; }

        EnumFASTATransferMode FASTATransferMode { get; }

        NewsPeriod NewsPeriod { get; }

        uint OrderDataRetainingDays { get; }

        string ZGWBroadCast { get; }

        PrintType PrintingConfiguration { get; }

        PrintFormat PrintingFormat { get; }

        AirJump AirJumpConfiguration { get; }

        ICOMLogTracingMode ICOMLogTracingModeConfig { get; }

        event PropertyChangedEventHandler PropertyChanged;

        event EventHandler<EnumConfigTypes> AppLanguageChanged;
    }
}
