using System;

namespace BMW.Authoring.Vehicle
{
    public class LcSwitch : BMW.Authoring.Vehicle.ILcSwitch, IHideObjectMembers
    {
        public string Number { get; set; }

        public string NumberText { get; set; }

        public string Value { get; set; }

        public string ValueText { get; set; }

        public LcSwitch(BMW.Rheingold.CoreFramework.Contracts.Vehicle.ILcSwitch lcSwitch)
        {
            if (lcSwitch != null)
            {
                Number = lcSwitch.Number;
                NumberText = lcSwitch.NumberText;
                Value = lcSwitch.Value;
                ValueText = lcSwitch.ValueText;
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
