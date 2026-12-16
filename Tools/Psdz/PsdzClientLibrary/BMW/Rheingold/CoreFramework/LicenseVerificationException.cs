using BMW.Rheingold.CoreFramework.Localization;
using System;
using BMW.Rheingold.CoreFramework.Utility;

namespace BMW.Rheingold.CoreFramework
{
    [Serializable]
    public class LicenseVerificationException : AppEndException
    {
        private readonly LicenseStatus licStatus;

        public LicenseStatus LicStatus => licStatus;

        public LicenseVerificationException(LicenseStatus status)
            : this(status, GetDefaultMessageNumber(status))
        {
        }

        public LicenseVerificationException(LicenseStatus status, string messageNumber)
            : base(new FormatedData(messageNumber))
        {
            licStatus = status;
            if (licStatus == LicenseStatus.VALID)
            {
                Log.Error("LicenseVerificationException.LicenseVerificationException()", " LicenseException with valid license not possible");
            }
        }

        private static string GetDefaultMessageNumber(LicenseStatus status)
        {
            if (status != LicenseStatus.INVALID)
            {
                return "#046";
            }
            return "#045";
        }
    }
}
