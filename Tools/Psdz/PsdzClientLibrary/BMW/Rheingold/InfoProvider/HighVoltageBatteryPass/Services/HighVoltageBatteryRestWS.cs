using System;
using System.Collections.Generic;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.HighVoltageBattery;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json;
using System.IO;
using System.Net;
using System.Text;

namespace BMW.Rheingold.InfoProvider.HighVoltageBatteryPass.Services
{
    public class HighVoltageBatteryRestWS : InfoProvider, IWebcallSpy
    {
        public HighVoltageBatteryPassResponse GetHighVoltageBatteryPass(string vin)
        {
            try
            {
                List<HighVoltageBatteryRequest> postRequest = CreateHighVoltageBatteryRequest(vin);
                using (HttpWebResponse httpWebResponse = BuildWebRequest(postRequest, BackendServiceType.HighVoltageBatteryPass).GetResponse() as HttpWebResponse)
                {
                    StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                string text = streamReader.ReadToEnd();
                                HighVoltageBatteryPassResponse result = JsonConvert.DeserializeObject<DvfResponse>(text)?.Data?[0]?.Children?[0]?.Attributes;
                                Log.Info(Log.CurrentMethod(), "Request was Succesfull. Response received. HttpStatusCode {0}", httpWebResponse.StatusCode);
                                Log.Info(Log.CurrentMethod(), "Response string: {0}", text);
                                return result;
                            }
                        }

                        string msg = "Stream that is used to read the body of the response from the server is null";
                        Log.Warning(Log.CurrentMethod(), msg);
                        return null;
                    }
                }
            }
            catch (WebException ex)
            {
                if ((HttpWebResponse)ex.Response != null)
                {
                    using (Stream stream2 = ((HttpWebResponse)ex.Response).GetResponseStream())
                    {
                        if (stream2 != null)
                        {
                            using (StreamReader streamReader2 = new StreamReader(stream2, Encoding.UTF8))
                            {
                                Response = streamReader2.ReadToEnd();
                                Log.Error(Log.CurrentMethod(), Response);
                            }
                        }
                    }

                    StatusCode = ((HttpWebResponse)ex.Response).StatusCode;
                }
                else
                {
                    Log.WarningException(Log.CurrentMethod(), ex);
                }

                return null;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                return null;
            }
        }

        private HttpWebRequest BuildWebRequest(object postRequest, BackendServiceType backendServiceType)
        {
            string s = JsonConvert.SerializeObject(postRequest, Formatting.Indented);
            HttpWebRequest httpWebRequest = GetWebRequest(new Uri(Url), backendServiceType) as HttpWebRequest;
            byte[] bytes = Encoding.UTF8.GetBytes(s);
            httpWebRequest.Method = "POST";
            httpWebRequest.ContentType = "application/json; charset=utf-8";
            httpWebRequest.Headers.Add("BMW-DVF-Contract-ID", "CPIO");
            using (Stream stream = httpWebRequest.GetRequestStream())
            {
                stream.Write(bytes, 0, bytes.Length);
                return httpWebRequest;
            }
        }

        private List<HighVoltageBatteryRequest> CreateHighVoltageBatteryRequest(string vin)
        {
            return new List<HighVoltageBatteryRequest>
            {
                new HighVoltageBatteryRequest
                {
                    Type = "vehicle",
                    Attributes = new Dictionary<string, bool>
                    {
                        {
                            "Vin",
                            true
                        }
                    },
                    Children = new List<DvfChild>
                    {
                        new DvfChild
                        {
                            Type = "Hvb",
                            Attributes = new Dictionary<string, bool>
                            {
                                {
                                    "HvbUid",
                                    true
                                },
                                {
                                    "cellPerformanceId",
                                    true
                                },
                                {
                                    "cellPerformanceCrc",
                                    true
                                },
                                {
                                    "cellContactSystemId",
                                    true
                                },
                                {
                                    "cellContactSystemCrc",
                                    true
                                }
                            }
                        }
                    },
                    Filter = new DvfFilter
                    {
                        Attribute = "Vin",
                        Operator = "=",
                        Value = vin
                    }
                }
            };
        }
    }
}