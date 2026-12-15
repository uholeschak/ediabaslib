using BMW.Rheingold.CoreFramework;
using System;

namespace BMW.Authoring.API.CalibrationValues
{
    public class RotorOffsetValues : IRotorOffsetValues, IHideObjectMembers
    {
        public bool Valid { get; }

        public double RotorOffsetAMRvalue { get; }

        public double RotorOffsetGMRvalue { get; }

        public string RotorOffsetAMRchecksum { get; }

        public string RotorOffsetGMRchecksum { get; }

        public RotorOffsetValues(double rotorOffsetAMRvalue, string rotorOffsetAMRchecksum, double rotorOffsetGMRvalue, string rotorOffsetGMRchecksum, bool status)
        {
            if (string.IsNullOrEmpty(rotorOffsetAMRchecksum) || string.IsNullOrEmpty(rotorOffsetGMRchecksum))
            {
                Log.Warning(Log.CurrentMethod(), "One of the Checksum were null: rotorOffsetAMRchecksum: " + rotorOffsetAMRchecksum + ", rotorOffsetGMRchecksum: " + rotorOffsetGMRchecksum);
                RotorOffsetAMRvalue = rotorOffsetAMRvalue;
                RotorOffsetGMRvalue = rotorOffsetGMRvalue;
                Valid = false;
            }
            else
            {
                int num = (int)Convert.ToDouble(rotorOffsetAMRchecksum.Replace(".0", ""));
                int num2 = (int)Convert.ToDouble(rotorOffsetGMRchecksum.Replace(".0", ""));
                RotorOffsetAMRvalue = rotorOffsetAMRvalue;
                RotorOffsetGMRvalue = rotorOffsetGMRvalue;
                RotorOffsetAMRchecksum = num.ToString("X");
                RotorOffsetGMRchecksum = num2.ToString("X");
                Valid = status;
            }
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
