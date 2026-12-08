using System;

namespace BMW.Rheingold.CoreFramework.Contracts.FASTA
{
    public struct FbmPingData
    {
        public DateTime FastaSessionStartTime { get; private set; }

        public string DistributionPartnerNumber { get; private set; }

        public string OutletNumber { get; private set; }

        public string DealerNumber { get; private set; }

        public bool IsEmpty
        {
            get
            {
                if (!string.IsNullOrEmpty(DistributionPartnerNumber) && !string.IsNullOrEmpty(OutletNumber) && !string.IsNullOrEmpty(DealerNumber))
                {
                    return FastaSessionStartTime == DateTime.MinValue;
                }
                return true;
            }
        }

        public FbmPingData(DateTime startTime, string distributionPartnerNumber, string outletNumber, string dealerNumber)
        {
            this = default(FbmPingData);
            FastaSessionStartTime = startTime;
            DistributionPartnerNumber = distributionPartnerNumber;
            OutletNumber = outletNumber;
            DealerNumber = dealerNumber;
        }
    }
}
