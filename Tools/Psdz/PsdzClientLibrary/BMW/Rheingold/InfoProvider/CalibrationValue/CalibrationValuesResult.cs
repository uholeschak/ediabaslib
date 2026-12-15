namespace BMW.Rheingold.InfoProvider.CalibrationValue
{
    public class CalibrationValuesResult
    {
        public double RotorOffsetAMRvalue { get; set; }

        public double RotorOffsetGMRvalue { get; set; }

        public string RotorOffsetAMRchecksum { get; set; }

        public string RotorOffsetGMRchecksum { get; set; }

        public bool RequestResult { get; set; }

        public CalibrationValuesResult(double rotorOffsetAMRvalue, double rotorOffsetGMRvalue, string rotorOffsetAMRchecksum, string rotorOffsetGMRchecksum, bool status)
        {
            RotorOffsetAMRchecksum = rotorOffsetAMRchecksum;
            RotorOffsetGMRchecksum = rotorOffsetGMRchecksum;
            RotorOffsetAMRvalue = rotorOffsetAMRvalue;
            RotorOffsetGMRvalue = rotorOffsetGMRvalue;
            RequestResult = status;
        }

        public CalibrationValuesResult()
        {
        }
    }
}
