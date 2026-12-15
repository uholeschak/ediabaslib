using System;
using System.Runtime.Serialization;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    [DataContract]
    public class PukMaintenanceScheduleInfo
    {
        [DataMember]
        public DateTime DueServiceDate { get; set; }

        [DataMember]
        public DateTime TodaysServiceDate { get; set; }

        [DataMember]
        public int DueServiceMileage { get; set; }

        [DataMember]
        public int TodaysServiceMileage { get; set; }

        public PukMaintenanceScheduleInfo()
        {
            DueServiceDate = DateTime.MinValue;
            TodaysServiceDate = DateTime.MinValue;
            DueServiceMileage = 0;
            TodaysServiceMileage = 0;
        }
    }
}
