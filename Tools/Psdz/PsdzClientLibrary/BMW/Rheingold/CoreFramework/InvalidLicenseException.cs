using System;

namespace BMW.Rheingold.CoreFramework
{
    [Serializable]
    [AuthorAPI]
    public class InvalidLicenseException : Exception
    {
        public InvalidLicenseException()
            : base("Invalid license; valid license unavailable;")
        {
        }

        public InvalidLicenseException(string msg)
            : base(msg)
        {
        }
    }
}
