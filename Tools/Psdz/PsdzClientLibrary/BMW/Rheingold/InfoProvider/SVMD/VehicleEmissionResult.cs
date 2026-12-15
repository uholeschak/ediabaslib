using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.SVMD.DTOs;

namespace BMW.Rheingold.InfoProvider.SVMD
{
    public class VehicleEmissionResult
    {
        public VehicleEmissionDto dto { get; set; }

        public IBoolResultObject resultObject { get; set; }
    }
}
