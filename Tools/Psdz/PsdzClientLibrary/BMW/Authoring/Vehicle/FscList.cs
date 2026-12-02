using System;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class FscList : IFscList, IHideObjectMembers
    {
        private readonly Vehicle authoringVehicle;

        private readonly List<IFsc> fscList = new List<IFsc>();

        public int Count => fscList.Count;

        public IEnumerator<IFsc> GetEnumerator()
        {
            return fscList.GetEnumerator();
        }

        public FscList(Vehicle v, IProgrammingSessionData programmingSessionData)
        {
            authoringVehicle = v;
            if (programmingSessionData == null || programmingSessionData.EnablingCodes == null || programmingSessionData.EnablingCodes.Count <= 0)
            {
                return;
            }
            foreach (EnablingCodeData enablingCode in programmingSessionData.EnablingCodes)
            {
                fscList.Add(new Fsc(authoringVehicle, enablingCode));
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
