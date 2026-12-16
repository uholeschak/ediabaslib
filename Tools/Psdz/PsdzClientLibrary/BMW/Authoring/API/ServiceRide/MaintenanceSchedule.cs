using System;

namespace BMW.Authoring.API.ServiceRide
{
    public class MaintenanceSchedule : IMaintenanceSchedule, IHideObjectMembers
    {
        public IApiResult ApiResult { get; set; }

        public DateTime DueServiceDate { get; set; }

        public DateTime TodaysServiceDate { get; set; }

        public int DueServiceMileage { get; set; }

        public int TodaysServiceMileage { get; set; }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
