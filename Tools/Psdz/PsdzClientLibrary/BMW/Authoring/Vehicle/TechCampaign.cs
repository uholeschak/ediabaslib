using System;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Authoring.Vehicle
{
    public class TechCampaign : ITechCampaign, IHideObjectMembers
    {
        public TechCampaignType TechCampaignType { get; }

        public TechCampaignStatus TechCampaignStatus { get; }

        public ITextContent Titel { get; }

        public string Sonderbefundnummer { get; }

        public TechCampaign(technicalCampaignType campaign)
        {
            Titel = new TextContent(campaign.description);
            Sonderbefundnummer = campaign.specialDefectCode;
            TechCampaignStatus = MapStatus(campaign.state);
            TechCampaignType = MapType(campaign.specialDefectCode);
        }

        private TechCampaignStatus MapStatus(technicalCampaignTypeState state)
        {
            switch (state)
            {
                case technicalCampaignTypeState.active:
                    return TechCampaignStatus.active;
                case technicalCampaignTypeState.open:
                    return TechCampaignStatus.open;
                case technicalCampaignTypeState.closed:
                    return TechCampaignStatus.closed;
                default:
                    return TechCampaignStatus.closed;
            }
        }

        private TechCampaignType MapType(string defectCode)
        {
            if (defectCode != null)
            {
                if (defectCode.Contains(TechnicalCampaignTypes.SACC.ToString()))
                {
                    return TechCampaignType.SACC;
                }
                if (defectCode.Contains(TechnicalCampaignTypes.INFO.ToString()))
                {
                    return TechCampaignType.INFO;
                }
            }
            return TechCampaignType.TA;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
