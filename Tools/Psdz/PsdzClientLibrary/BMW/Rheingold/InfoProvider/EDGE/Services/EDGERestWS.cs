using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json;
using System.ComponentModel;
using System.IO;
using System.Net;
using System.Text;

namespace BMW.Rheingold.InfoProvider.EDGE.Services
{
    [DesignerCategory("")]
    public class EDGERestWS : InfoProvider, IWebcallSpy
    {
        public HttpStatusCode HttpPost(object batteryData)
        {
            try
            {
                return PostRequest(batteryData);
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        private HttpStatusCode PostRequest(object postData)
        {
            try
            {
                string s = JsonConvert.SerializeObject(postData, Formatting.Indented);
                HttpWebRequest obj = GetWebRequest(new Uri(base.Url), BackendServiceType.EDGESpeedlink) as HttpWebRequest;
                byte[] bytes = Encoding.UTF8.GetBytes(s);
                obj.ContentLength = bytes.Length;
                obj.Method = "POST";
                obj.ContentType = "application/json; charset=utf-8";
                Stream requestStream = obj.GetRequestStream();
                requestStream.Write(bytes, 0, bytes.Length);
                requestStream.Close();
                using (HttpWebResponse httpWebResponse = obj.GetResponse() as HttpWebResponse)
                {
                    base.StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    if (httpWebResponse.StatusCode != HttpStatusCode.OK && httpWebResponse.StatusCode != HttpStatusCode.Created)
                    {
                        Log.Warning(Log.CurrentMethod(), "Request failed. Received HTTP {0}", httpWebResponse.StatusCode);
                    }
                    return base.StatusCode.Value;
                }
            }
            catch (WebException ex)
            {
                if ((HttpWebResponse)ex.Response != null)
                {
                    using (Stream stream = ((HttpWebResponse)ex.Response).GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                base.Response = streamReader.ReadToEnd();
                                Log.Error(Log.CurrentMethod(), base.Response);
                            }
                        }
                    }
                    return ((HttpWebResponse)ex.Response).StatusCode;
                }
                throw;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }
    }
}
