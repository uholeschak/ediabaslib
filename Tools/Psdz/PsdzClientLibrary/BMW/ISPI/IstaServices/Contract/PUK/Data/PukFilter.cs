using System;

namespace BMW.ISPI.IstaServices.Contract.PUK.Data
{
    public class PukFilter
    {
        public static DateTime DefaultStartDate => DateTime.Today.AddDays(-3.0);

        public static DateTime DefaultEndDate => DateTime.Today;

        public string Vin17 { get; set; }

        public string OutletFilter { get; set; }

        public bool OnlyWithOpenActions { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public int? DataRetainingDays { get; set; }

        public PukFilter()
        {
            EndDate = DefaultEndDate;
            StartDate = DefaultStartDate;
        }
    }
}
