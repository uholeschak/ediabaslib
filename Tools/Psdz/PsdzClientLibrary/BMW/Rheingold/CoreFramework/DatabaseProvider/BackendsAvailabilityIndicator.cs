namespace BMW.Rheingold.CoreFramework.DatabaseProvider
{
    public class BackendsAvailabilityIndicator
    {
        public bool IsDOMAvailable { get; set; }

        public bool IsSsl2Available { get; set; }

        public bool IsTecCampaignsAvailable { get; set; }

        public bool IsRepHistoryAvailable { get; set; }
    }
}
