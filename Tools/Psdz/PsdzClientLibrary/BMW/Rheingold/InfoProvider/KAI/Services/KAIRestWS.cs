using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.InfoProvider.KAI.Models;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json;

namespace BMW.Rheingold.InfoProvider.KAI.Services
{
    internal class KAIRestWS : InfoProvider, IWebcallSpy
    {
        private const string DateFormat = "dd-MM-yyyy";
        public SendServiceEntryResponse SendMaintenanceEntry(string buNo, SendServiceEntryRequest serviceEntryRequest)
        {
            HttpWebRequest webRequest = PostKAIHttpWebRequest(BackendServiceType.KAISendMaintenanceEntry, "POST", buNo, serviceEntryRequest);
            return SendServiceHistoryVehicleEntry(webRequest, "SendMaintenanceEntry");
        }

        public GetHistoryVehicleLP2Response GetServiceHistoryLP2(string buNo)
        {
            HttpWebRequest kAIHttpWebRequest = GetKAIHttpWebRequest(BackendServiceType.KAIGetServiceHistory, "GET", buNo);
            return GetServiceHistoryVehicle(kAIHttpWebRequest, "GetServiceHistoryLP2");
        }

        public GetVehicleServiceForecastResponse GetVehicleServiceForecast(string buNo)
        {
            HttpWebRequest kAIHttpWebRequest = GetKAIHttpWebRequest(BackendServiceType.KAIServiceForecast, "GET", buNo);
            return GetVehicleServiceForecast(kAIHttpWebRequest, "GetVehicleServiceForecast");
        }

        private GetVehicleServiceForecastResponse GetVehicleServiceForecast(HttpWebRequest webRequest, [CallerMemberName] string methodName = "")
        {
            try
            {
                using (HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse)
                {
                    StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                Response = streamReader.ReadToEnd();
                                using (StringReader reader = new StringReader(Response))
                                {
                                    return (GetVehicleServiceForecastResponse)new JsonSerializer
                                    {
                                        DateFormatString = "dd-MM-yyyy"
                                    }.Deserialize(reader, typeof(GetVehicleServiceForecastResponse));
                                }
                            }
                        }

                        string msg = "Stream that is used to read the body of the response from the server is null";
                        Log.Warning(methodName, msg);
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
                                Log.Error(methodName, Response);
                            }
                        }
                    }

                    return null;
                }

                throw;
            }
            catch (Exception exception)
            {
                Log.WarningException(methodName, exception);
                throw;
            }
        }

        private GetHistoryVehicleLP2Response GetServiceHistoryVehicle(HttpWebRequest webRequest, [CallerMemberName] string methodName = "")
        {
            try
            {
                using (HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse)
                {
                    StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                Response = streamReader.ReadToEnd();
                                using (StringReader reader = new StringReader(Response))
                                {
                                    return (GetHistoryVehicleLP2Response)new JsonSerializer
                                    {
                                        DateFormatString = "dd-MM-yyyy"
                                    }.Deserialize(reader, typeof(GetHistoryVehicleLP2Response));
                                }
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
                                Log.Error(methodName, Response);
                            }
                        }
                    }

                    return null;
                }

                throw;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        private SendServiceEntryResponse SendServiceHistoryVehicleEntry(HttpWebRequest webRequest, [CallerMemberName] string methodName = "")
        {
            try
            {
                using (HttpWebResponse httpWebResponse = webRequest.GetResponse() as HttpWebResponse)
                {
                    StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                Response = streamReader.ReadToEnd();
                                using (StringReader reader = new StringReader(Response))
                                {
                                    return (SendServiceEntryResponse)new JsonSerializer
                                    {
                                        DateFormatString = "dd-MM-yyyy"
                                    }.Deserialize(reader, typeof(SendServiceEntryResponse));
                                }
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
                HttpWebResponse httpWebResponse2 = (HttpWebResponse)ex.Response;
                if (httpWebResponse2 != null)
                {
                    using (Stream stream2 = httpWebResponse2.GetResponseStream())
                    {
                        if (stream2 != null)
                        {
                            using (StreamReader streamReader2 = new StreamReader(stream2, Encoding.UTF8))
                            {
                                Response = streamReader2.ReadToEnd();
                                Log.Error(methodName, Response);
                                using (StringReader reader2 = new StringReader(Response))
                                {
                                    JsonSerializer jsonSerializer = new JsonSerializer
                                    {
                                        DateFormatString = "dd-MM-yyyy"
                                    };
                                    switch (httpWebResponse2.StatusCode)
                                    {
                                        case HttpStatusCode.BadRequest:
                                        case HttpStatusCode.Unauthorized:
                                        case HttpStatusCode.Forbidden:
                                        case HttpStatusCode.NotFound:
                                        case HttpStatusCode.InternalServerError:
                                        {
                                            ErrorsResponse errorsResponse = (ErrorsResponse)jsonSerializer.Deserialize(reader2, typeof(ErrorsResponse));
                                            return new SendServiceEntryResponse
                                            {
                                                Errors = errorsResponse.Errors
                                            };
                                        }

                                        case HttpStatusCode.Conflict:
                                        {
                                            ErrorDto item = (ErrorDto)jsonSerializer.Deserialize(reader2, typeof(ErrorDto));
                                            return new SendServiceEntryResponse
                                            {
                                                Errors = new List<ErrorDto>
                                                {
                                                    item
                                                }
                                            };
                                        }

                                        default:
                                            return new SendServiceEntryResponse
                                            {
                                                Errors = new List<ErrorDto>
                                                {
                                                    new ErrorDto
                                                    {
                                                        ErrorCode = httpWebResponse2.StatusCode.ToString(),
                                                        Message = "Unknown error"
                                                    }
                                                }
                                            };
                                    }
                                }
                            }
                        }
                    }

                    return null;
                }

                throw;
            }
            catch (Exception exception)
            {
                Log.WarningException(Log.CurrentMethod(), exception);
                throw;
            }
        }

        private HttpWebRequest GetKAIHttpWebRequest(BackendServiceType backendServiceType, string httpMethod, string buNo)
        {
            HttpWebRequest obj = GetWebRequest(new Uri(Url), backendServiceType) as HttpWebRequest;
            obj.Method = httpMethod;
            obj.Headers.Add("Auth-Buno", buNo);
            return obj;
        }

        private HttpWebRequest PostKAIHttpWebRequest(BackendServiceType backendServiceType, string httpMethod, string buNo, SendServiceEntryRequest serviceEntryRequest)
        {
            HttpWebRequest obj = GetWebRequest(new Uri(Url), backendServiceType) as HttpWebRequest;
            obj.Headers.Add("Auth-Buno", buNo);
            obj.ContentType = "application/json; charset=utf-8";
            obj.Method = httpMethod;
            string s = JsonConvert.SerializeObject(serviceEntryRequest, Formatting.Indented);
            byte[] bytes = Encoding.UTF8.GetBytes(s);
            Stream requestStream = obj.GetRequestStream();
            requestStream.Write(bytes, 0, bytes.Length);
            requestStream.Close();
            return obj;
        }
    }
}