using System;
using BMW.Rheingold.CoreFramework.Contracts;
using System.Collections.Generic;

namespace BMW.Authoring.Vehicle
{
    public class Verbraucher : IVerbraucher, IHideObjectMembers
    {
        public int EFuseId { get; set; }

        public IList<double> EFuse_Nennwert { get; set; }

        public IList<string> Grobzeichen { get; set; }

        public IList<ITextLocator> Langnamen { get; set; }

        public IList<string> Kurznamen { get; set; }

        public IList<string> Durchschliff { get; set; }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
