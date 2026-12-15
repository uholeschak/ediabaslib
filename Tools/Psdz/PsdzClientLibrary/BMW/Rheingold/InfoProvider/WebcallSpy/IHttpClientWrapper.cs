using System.Net;

namespace BMW.Rheingold.InfoProvider.WebcallSpy
{
    public interface IHttpClientWrapper
    {
        bool PreAuthenticate { get; set; }

        int Timeout { get; set; }

        NetworkCredential Credentials { get; set; }

        string Url { get; set; }
    }
}
