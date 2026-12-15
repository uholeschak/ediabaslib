using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SVMD;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Text;
using System.Xml.Serialization;

namespace BMW.Rheingold.InfoProvider.SVMD.Services;

[DesignerCategory("")]
public class SvmdRestWS : InfoProvider, IWebcallSpy
{
    private readonly bool useProdEnv = ConfigSettings.getConfigStringAsBoolean("Bmw.Rheingold.Programming.Svmdprodbackend.Enabled", defaultValue: false);

    private WebExceptionStatus HttpGet(BackendServiceType backendServiceType)
    {
        WebExceptionStatus result = WebExceptionStatus.Success;
        try
        {
            base.Response = string.Empty;
            HttpWebRequest httpWebRequest = GetWebRequest(new Uri(base.Url), backendServiceType) as HttpWebRequest;
            httpWebRequest.Method = "GET";
            httpWebRequest.ContentLength = 0L;
            httpWebRequest.ContentType = "text/xml";
            if (useProdEnv)
            {
                httpWebRequest.Headers["x-trc-backend-env"] = "prod";
            }
            using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
            {
                base.StatusCode = httpWebResponse.StatusCode;
                InfoProvider.LogTRCHeaders(httpWebResponse);
                if (httpWebResponse.StatusCode != HttpStatusCode.OK)
                {
                    Log.Warning("SvmdRestWS.HttpGet()", "Request failed. Received HTTP {0}", httpWebResponse.StatusCode);
                }
                else
                {
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                base.Response = streamReader.ReadToEnd();
                                Log.Debug("SvmdRestWS.HttpGet()", "resultStr: {0}", base.Response);
                            }
                        }
                        else
                        {
                            Log.Warning("SvmdRestWS.HttpGet()", "Stream that is used to read the body of the response from the server is null");
                        }
                    }
                }
            }
        }
        catch (WebException ex)
        {
            HttpWebResponse httpWebResponse2 = (HttpWebResponse)ex.Response;
            if (httpWebResponse2 != null)
            {
                base.StatusCode = httpWebResponse2.StatusCode;
                using (Stream stream2 = httpWebResponse2.GetResponseStream())
                {
                    if (stream2 != null)
                    {
                        using (StreamReader streamReader2 = new StreamReader(stream2, Encoding.UTF8))
                        {
                            base.Response = streamReader2.ReadToEnd();
                            Log.Error(Log.CurrentMethod(), base.Response);
                        }
                    }
                }
            }
            else
            {
                Log.Error(Log.CurrentMethod(), "Response was empty. Exception: " + ex);
            }
            return ex.Status;
        }
        catch (Exception exception)
        {
            Log.WarningException("SvmdRestWS.HttpGet()", exception);
            throw;
        }
        return result;
    }

    public SVMDResponse<T> HttpGet<T>(BackendServiceType backendServiceType) where T : class
    {
        SVMDResponse<T> result = null;
        try
        {
            WebExceptionStatus webExceptionStatus = HttpGet(backendServiceType);
            if (string.IsNullOrEmpty(base.Response))
            {
                SvmdError svmdError = new SvmdError();
                int num = (int)webExceptionStatus;
                svmdError.Ecode = num.ToString();
                svmdError.ErrorText = webExceptionStatus.ToString();
                result = new SVMDResponse<T>(svmdError);
            }
            else
            {
                bool flag = base.Response.Contains("ecode");
                using (StringReader textReader = new StringReader(base.Response))
                {
                    result = ((!flag) ? new SVMDResponse<T>((T)new XmlSerializer(typeof(T)).Deserialize(textReader)) : new SVMDResponse<T>((SvmdError)new XmlSerializer(typeof(SvmdError)).Deserialize(textReader)));
                }
            }
        }
        catch (Exception exception)
        {
            Log.WarningException("SvmdRestWS.HttpGet<T>()", exception);
            throw;
        }
        return result;
    }
}
