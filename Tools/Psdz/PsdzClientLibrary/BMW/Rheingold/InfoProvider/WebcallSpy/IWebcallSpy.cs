using System.Net;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    public interface IWebcallSpy
    {
        int Timeout { get; set; }

        string Request { get; }

        string Response { get; }

        HttpStatusCode? StatusCode { get; }
    }
}
