using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Utility;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace BMW.Rheingold.InfoProvider.CeSIM.Services;

internal class CESIMService : InfoProvider, IWebcallSpy
{
    internal HttpWebResponse SendCeSIMData(string message)
    {
        base.Request = message;
        StringBuilder stringBuilder = new StringBuilder();
        HttpWebRequest httpWebRequest = CreateRequest(message);
        HttpWebResponse httpWebResponse = null;
        string value;
        try
        {
            httpWebResponse = httpWebRequest.GetResponseAsync().Result as HttpWebResponse;
            base.StatusCode = httpWebResponse.StatusCode;
            stringBuilder.AppendLine($"StatusCode: {httpWebResponse.StatusCode}");
            value = ReadStreamFromResponseAsync(httpWebResponse).Result;
            stringBuilder.AppendLine(value);
        }
        catch
        {
            value = string.Empty;
        }
        if (string.IsNullOrEmpty(value))
        {
            stringBuilder.AppendLine("No response content available.");
        }
        base.Response = stringBuilder.ToString();
        return httpWebResponse;
    }

    private Task<string> ReadStreamFromResponseAsync(WebResponse response)
    {
        using (Stream stream = response.GetResponseStream())
        {
            using (StreamReader streamReader = new StreamReader(stream))
            {
                return streamReader.ReadToEndAsync();
            }
        }
    }

    private HttpWebRequest CreateRequest(string message)
    {
        HttpWebRequest httpWebRequest = GetWebRequest(new Uri(base.Url), BackendServiceType.CeSIM) as HttpWebRequest;
        if (!base.PreAuthenticate && BMW.Rheingold.CoreFramework.CoreFramework.OSSModeActive)
        {
            httpWebRequest.ClientCertificates.Add(CertificateInstaller.GetOssCertificateFromStore());
            httpWebRequest.Headers["Authorization"] = "Basic " + Convert.ToBase64String(Encoding.ASCII.GetBytes(ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Username", "istanext") + ":" + ConfigSettings.getConfigString("BMW.Rheingold.WebService.NetworkCredential.Password", "ZkvDkROqrRi36N0JhHYDbkPWuSmlUhgj")));
        }
        byte[] bytes = Encoding.UTF8.GetBytes(message);
        httpWebRequest.Method = "PUT";
        httpWebRequest.ContentType = "application/json; charset=utf-8";
        httpWebRequest.Headers.Add("BMW-request-id", Guid.NewGuid().ToString());
        httpWebRequest.AllowAutoRedirect = true;
        httpWebRequest.ServicePoint.Expect100Continue = InfoProvider.Expect100Continue;
        Stream requestStream = httpWebRequest.GetRequestStream();
        requestStream.Write(bytes, 0, bytes.Length);
        requestStream.Close();
        return httpWebRequest;
    }
}
