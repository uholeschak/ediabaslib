namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs
{
    public class VehicleVin7ResolverVehicleDto
    {
        public string vinLong { get; set; }

        public VehicleVin7ResolverVehicleTypeDto type { get; set; } = new VehicleVin7ResolverVehicleTypeDto();

        public VehicleVin7ResolverVehicleBasicTypeDto basicType { get; set; } = new VehicleVin7ResolverVehicleBasicTypeDto();
    }
}
