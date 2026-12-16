using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;
using BMW.Rheingold.CoreFramework.Contracts;

namespace BMW.Rheingold.InfoProvider.SVMD
{
    public class VehicleEmissionResult
    {
        public VehicleEmissionDto dto { get; set; }

        public IBoolResultObject resultObject { get; set; }
    }
}
