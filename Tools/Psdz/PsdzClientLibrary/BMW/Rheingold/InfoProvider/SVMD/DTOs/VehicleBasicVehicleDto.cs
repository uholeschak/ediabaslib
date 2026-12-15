using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs;

namespace BMW.Rheingold.InfoProvider.SVMD.DTOs
{
    public class VehicleBasicVehicleDto
    {
        public VehicleTypeTypeDto vehicleType { get; set; } = new VehicleTypeTypeDto();

        public DateTime prodDate { get; set; }

        public bool prodDateSpecified { get; set; }

        public SerialNumberTypeDto[] serialNumbers { get; set; } = Array.Empty<SerialNumberTypeDto>();

        public string vinLong { get; set; }

        public string vinType { get; set; }

        public string F2Date { get; set; }

        public VehicleBasicDistributionDto distributionData { get; set; } = new VehicleBasicDistributionDto();
    }
}
