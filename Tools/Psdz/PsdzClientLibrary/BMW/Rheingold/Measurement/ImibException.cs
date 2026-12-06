using System;

namespace BMW.Rheingold.Measurement
{
    public class ImibException : Exception
    {
        public string ScpiErrorMessage { get; private set; }

        public ImibException(string message, Exception innerException, string scpiErrorMessage)
            : base(message, innerException)
        {
            ScpiErrorMessage = scpiErrorMessage;
        }
    }
}
