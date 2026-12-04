using BMW.Rheingold.CoreFramework.Localization;
using System;

namespace BMW.Rheingold.CoreFramework
{
    [Serializable]
    public class AppEndException : AppException
    {
        public AppEndException(FormatedData msg)
            : base(msg)
        {
        }

        public AppEndException(FormatedData msg, FormatedData details)
            : base(msg, details)
        {
        }
    }
}
