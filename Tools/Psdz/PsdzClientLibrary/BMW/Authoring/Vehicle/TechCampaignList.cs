using System;
using System.Collections.Generic;
using System.Linq;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Authoring.Vehicle
{
    public class TechCampaignList : ITechCampaignList, IHideObjectMembers
    {
        private readonly List<ITechCampaign> campaigns = new List<ITechCampaign>();

        public int Count => campaigns.Count;

        public IEnumerator<ITechCampaign> GetEnumerator()
        {
            return campaigns.GetEnumerator();
        }

        public ITechCampaign TechCampaign_GetByNr(string Sonderbefundnummer)
        {
            return campaigns.FirstOrDefault((ITechCampaign c) => c.Sonderbefundnummer.Equals(Sonderbefundnummer, StringComparison.InvariantCultureIgnoreCase));
        }

        public TechCampaignList(BMW.Rheingold.CoreFramework.DatabaseProvider.Vehicle vehicle)
        {
            foreach (technicalCampaignType technicalCampaign in vehicle.TechnicalCampaigns)
            {
                campaigns.Add(new TechCampaign(technicalCampaign));
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
