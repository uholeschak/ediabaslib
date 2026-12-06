using System;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaOperation.Contract.ServiceProgram
{
    [DataContract]
    public class ServiceProgramCalendarSelectionAction : ServiceProgramAction
    {
        [DataMember]
        public int Mode { get; private set; }

        [DataMember]
        public DateTime Displayed { get; private set; }

        [DataMember]
        public DateTime? Selected { get; private set; }

        public ServiceProgramCalendarSelectionAction(DateTime displayed, int mode, DateTime? selected)
        {
            Mode = mode;
            Displayed = displayed;
            Selected = selected;
        }
    }
}
