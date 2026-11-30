using System;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class LcSwitchList : BMW.Authoring.Vehicle.ILcSwitchList, IHideObjectMembers
    {
        private readonly List<BMW.Authoring.Vehicle.ILcSwitch> lcSwitches = new List<BMW.Authoring.Vehicle.ILcSwitch>();

        public int Count => lcSwitches.Count;

        public IEnumerator<BMW.Authoring.Vehicle.ILcSwitch> GetEnumerator()
        {
            return lcSwitches.GetEnumerator();
        }

        public LcSwitchList(BMW.Rheingold.CoreFramework.Contracts.Vehicle.ILcSwitchList rheindgoldLcSwitches)
        {
            if (rheindgoldLcSwitches == null)
            {
                return;
            }
            foreach (BMW.Rheingold.CoreFramework.Contracts.Vehicle.ILcSwitch rheindgoldLcSwitch in rheindgoldLcSwitches)
            {
                lcSwitches.Add(new LcSwitch(rheindgoldLcSwitch));
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
