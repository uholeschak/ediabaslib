using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using System;
using System.IO;
using System.Net;
using System.Text;

#pragma warning disable CA2200
namespace BMW.Rheingold.InfoProvider.SeamLM2.Services
{
    public class SeamLM2RestWS : InfoProvider, IWebcallSpy
    {
        public string GetDemandsByVinAndDemandCategory()
        {
            try
            {
                HttpWebRequest obj = GetWebRequest(new Uri(base.Url), BackendServiceType.SeamLM2DemandByCategory) as HttpWebRequest;
                obj.Method = "GET";
                obj.ContentType = "application/json";
                using (HttpWebResponse httpWebResponse = obj.GetResponse() as HttpWebResponse)
                {
                    base.StatusCode = httpWebResponse.StatusCode;
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                base.Response = streamReader.ReadToEnd();
                                Log.Info("SeamLM2RestWS.GetDemandsByVinAndDemandCategory", "Request was Succesfull. Response received. HttpStatusCode {0}", httpWebResponse.StatusCode);
                                return base.Response;
                            }
                        }
                        string msg = "Stream that is used to read the body of the response from the server is null.";
                        Log.Warning("LM2RestWS.GetDemandsByVinAndDemandCategory", msg);
                        return null;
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
                                Log.Error("LM2RestWS.GetDemandsByVinAndDemandCategory", base.Response);
                                return base.Response;
                            }
                        }
                    }
                    Log.Warning("LM2RestWS.GetDemandsByVinAndDemandCategory", $"Response is not ok, status code: {httpWebResponse2.StatusCode}");
                    return null;
                }
                throw ex;
            }
            catch (Exception ex2)
            {
                throw ex2;
            }
        }
    }
}
