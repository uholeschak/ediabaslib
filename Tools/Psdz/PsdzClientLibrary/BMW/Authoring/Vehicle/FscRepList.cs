using System;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System.Collections.Generic;
using System.Linq;

namespace BMW.Authoring.Vehicle
{
    public class FscRepList : IFscRepList, IHideObjectMembers
    {
        private readonly List<IFsc> fscRepList = new List<IFsc>();

        public int Count => fscRepList.Count;

        public IEnumerator<IFsc> GetEnumerator()
        {
            return fscRepList.GetEnumerator();
        }

        public FscRepList(Vehicle authoringVehicle, IProgrammingSessionData programmingSessionData)
        {
            if (programmingSessionData?.RepEnablingCodes?.Any() != true)
            {
                return;
            }
            foreach (IFSCProvided repEnablingCode in programmingSessionData.RepEnablingCodes)
            {
                Fsc fsc = new Fsc(authoringVehicle, repEnablingCode);
                if (fsc != null && !fscRepList.Any((IFsc x) => FscConsideredEqual(fsc, x)))
                {
                    fscRepList.Add(fsc);
                }
            }
        }

        private static bool FscConsideredEqual(IFsc fsc1, IFsc fsc2)
        {
            if (fsc1 == null || fsc2 == null)
            {
                return fsc1 == fsc2;
            }
            if (fsc1.Applikationsnummer == fsc2.Applikationsnummer)
            {
                return fsc1.UpgradeIndex == fsc2.UpgradeIndex;
            }
            return false;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
