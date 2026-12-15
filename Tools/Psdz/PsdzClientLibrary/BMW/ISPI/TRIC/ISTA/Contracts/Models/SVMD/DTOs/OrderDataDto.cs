using System.Collections.Generic;

namespace BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD.DTOs
{
    public class OrderDataDto
    {
        public string WheelAlignmentCode { get; set; }

        public List<string> SxCodes { get; set; } = new List<string>();

        public string TestGroup { get; set; }

        public string ILevelWerk { get; set; }

        public string SoftwareId { get; set; }
    }
}
