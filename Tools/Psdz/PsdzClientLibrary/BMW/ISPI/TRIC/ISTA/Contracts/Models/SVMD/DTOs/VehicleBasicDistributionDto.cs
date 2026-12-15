namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs
{
    public class VehicleBasicDistributionDto
    {
        public string orderNo { get; set; }

        public NewVehicleState newVehicle { get; set; } = new NewVehicleState();
    }
}
