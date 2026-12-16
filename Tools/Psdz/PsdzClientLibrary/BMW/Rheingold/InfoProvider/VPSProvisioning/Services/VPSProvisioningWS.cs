using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json;
using System;
using System.IO;
using System.Net;
using System.Text;
using BMW.Rheingold.InfoProvider.VPSProvisioning.DTOs;

namespace BMW.Rheingold.InfoProvider.VPSProvisioning.Services
{
    internal class VPSProvisioningWS : InfoProvider, IWebcallSpy
    {
        public IBoolResultObject<string> HttpGetRequest(string vin)
        {
            string method = Log.CurrentMethod();
            base.Response = string.Empty;
            IBoolResultObject<string> result = new BoolResultObject<string>();
            try
            {
                HttpWebRequest httpWebRequest = GetWebRequest(new Uri(base.Url), BackendServiceType.VPSProvisioning) as HttpWebRequest;
                httpWebRequest.Method = "GET";
                SetHeaders(httpWebRequest, vin);
                httpWebRequest.ContentLength = 0L;
                httpWebRequest.ContentType = "application/json";
                using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
                {
                    base.StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    if (httpWebResponse.StatusCode == HttpStatusCode.OK)
                    {
                        using (Stream stream = httpWebResponse.GetResponseStream())
                        {
                            if (stream != null)
                            {
                                using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                                {
                                    base.Response = streamReader.ReadToEnd();
                                    Log.Info(method, "resultStr: {0}", base.Response);
                                    try
                                    {
                                        VPSResponse vPSResponse = JsonConvert.DeserializeObject<VPSResponse>(base.Response);
                                        if (!string.IsNullOrEmpty(vPSResponse.tarball))
                                        {
                                            string tarball = vPSResponse.tarball;
                                            Log.Info(method, "Provisioning data: {0}", tarball);
                                            string tempFolder = ConfigSettings.GetTempFolder();
                                            tempFolder = Path.Combine(tempFolder, Path.GetRandomFileName());
                                            tempFolder = Path.ChangeExtension(tempFolder, ".tar.gz");
                                            File.WriteAllText(tempFolder, tarball);
                                            result = new BoolResultObject<string>(BoolResultObject.SuccessResult, tempFolder)
                                            {
                                                StatusCode = (int)base.StatusCode.Value
                                            };
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        Log.Error(method, "Exception while saving Tarball:" + ex.Message);
                                    }
                                }
                            }
                            else
                            {
                                Log.Warning(method, "Stream that is used to read the body of the response from the server is null");
                            }
                        }
                    }
                    else
                    {
                        Log.Info(method, "StatusCode: {0}", httpWebResponse.StatusCode);
                        result = new BoolResultObject<string>
                        {
                            StatusCode = (int)base.StatusCode.Value,
                            ErrorCode = httpWebResponse.StatusCode.ToString(),
                            ErrorMessage = httpWebResponse.StatusDescription
                        };
                    }
                }
            }
            catch (WebException ex2)
            {
                HttpWebResponse httpWebResponse2 = (HttpWebResponse)ex2.Response;
                if (httpWebResponse2 != null)
                {
                    result = new BoolResultObject<string>
                    {
                        StatusCode = (int)httpWebResponse2.StatusCode,
                        ErrorCode = httpWebResponse2.StatusCode.ToString(),
                        ErrorMessage = httpWebResponse2.StatusDescription
                    };
                }
                Log.Warning(Log.CurrentMethod(), $"Response is not OK, status code: {httpWebResponse2.StatusCode}");
            }
            catch (Exception ex3)
            {
                Log.Error(Log.CurrentMethod(), ex3.Message);
            }
            return result;
        }

        public IBoolResultObject<string> HttpPostRequest(string vehicleData, string vin)
        {
            string method = Log.CurrentMethod();
            base.Response = string.Empty;
            IBoolResultObject<string> boolResultObject = new BoolResultObject<string>();
            try
            {
                HttpWebRequest httpWebRequest = GetWebRequest(new Uri(base.Url), BackendServiceType.VPSProvisioning) as HttpWebRequest;
                httpWebRequest.Method = "POST";
                SetHeaders(httpWebRequest, vin, "PreparationStatus");
                httpWebRequest.ContentType = "application/json";
                VPSPayload value = new VPSPayload
                {
                    vehicleData = vehicleData
                };
                string text;
                using (StringWriter stringWriter = new StringWriter())
                {
                    JsonSerializer jsonSerializer = new JsonSerializer();
                    jsonSerializer.Formatting = Formatting.Indented;
                    jsonSerializer.Serialize(stringWriter, value);
                    text = stringWriter.ToString();
                }
                byte[] bytes = Encoding.UTF8.GetBytes(text);
                httpWebRequest.ContentLength = bytes.Length;
                using (Stream stream = httpWebRequest.GetRequestStream())
                {
                    using (StreamWriter streamWriter = new StreamWriter(stream))
                    {
                        streamWriter.Write(text);
                        streamWriter.Flush();
                    }
                }
                using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
                {
                    base.StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream2 = httpWebResponse.GetResponseStream())
                    {
                        if (stream2 != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream2, Encoding.UTF8))
                            {
                                base.Response = streamReader.ReadToEnd();
                                Log.Info(method, "resultStr: {0}", base.Response);
                                try
                                {
                                    SessionResponse sessionResponse = JsonConvert.DeserializeObject<SessionResponse>(base.Response);
                                    boolResultObject = new BoolResultObject<string>(BoolResultObject.SuccessResult, sessionResponse.SessionId)
                                    {
                                        StatusCode = (int)base.StatusCode.Value
                                    };
                                    return boolResultObject;
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(method, "Deserialization exception:" + ex.Message);
                                }
                            }
                        }
                        else
                        {
                            Log.Warning(method, "Stream that is used to read the body of the response from the server is null");
                        }
                    }
                }
            }
            catch (WebException ex2)
            {
                HttpWebResponse httpWebResponse2 = (HttpWebResponse)ex2.Response;
                if (httpWebResponse2 != null)
                {
                    boolResultObject = new BoolResultObject<string>
                    {
                        StatusCode = (int)httpWebResponse2.StatusCode
                    };
                    boolResultObject.SetValues(result: false, httpWebResponse2.StatusCode.ToString(), httpWebResponse2.StatusDescription);
                }
                Log.Warning(method, $"Response is not OK, status code: {httpWebResponse2.StatusCode}");
            }
            catch (Exception ex3)
            {
                Log.Error(method, ex3.Message);
            }
            return boolResultObject;
        }

        public IBoolResultObject HttpPutRequest(string vehicleFeedbackType, string vehicleData, string vin)
        {
            string method = Log.CurrentMethod();
            base.Response = string.Empty;
            IBoolResultObject boolResultObject = new BoolResultObject();
            try
            {
                HttpWebRequest httpWebRequest = GetWebRequest(new Uri(base.Url), BackendServiceType.VPSProvisioning) as HttpWebRequest;
                httpWebRequest.Method = "PUT";
                SetHeaders(httpWebRequest, vin, vehicleFeedbackType);
                httpWebRequest.ContentLength = vehicleData.Length;
                httpWebRequest.ContentType = "application/json";
                PrepareVPSPutPayload(vehicleFeedbackType, vehicleData, httpWebRequest);
                using (HttpWebResponse httpWebResponse = httpWebRequest.GetResponse() as HttpWebResponse)
                {
                    base.StatusCode = httpWebResponse.StatusCode;
                    InfoProvider.LogTRCHeaders(httpWebResponse);
                    using (Stream stream = httpWebResponse.GetResponseStream())
                    {
                        if (stream != null)
                        {
                            using (StreamReader streamReader = new StreamReader(stream, Encoding.UTF8))
                            {
                                base.Response = streamReader.ReadToEnd();
                                Log.Info(method, "resultStr: {0}", base.Response);
                                try
                                {
                                    string result = JsonConvert.DeserializeObject<string>(base.Response);
                                    boolResultObject = new BoolResultObject<string>(BoolResultObject.SuccessResult, result)
                                    {
                                        StatusCode = (int)base.StatusCode.Value
                                    };
                                    return boolResultObject;
                                }
                                catch (Exception ex)
                                {
                                    Log.Error(method, ex.Message);
                                }
                            }
                        }
                        else
                        {
                            Log.Warning(method, "Stream that is used to read the body of the response from the server is null");
                        }
                    }
                }
            }
            catch (WebException ex2)
            {
                if (ex2.Response != null)
                {
                    HttpWebResponse httpWebResponse2 = (HttpWebResponse)ex2.Response;
                    if (httpWebResponse2 != null)
                    {
                        boolResultObject = new BoolResultObject<string>
                        {
                            StatusCode = (int)httpWebResponse2.StatusCode
                        };
                        boolResultObject.SetValues(result: false, httpWebResponse2.StatusCode.ToString(), httpWebResponse2.StatusDescription);
                    }
                    Log.Warning(method, $"Response is not OK, status code: {httpWebResponse2.StatusCode}");
                }
                Log.Warning(method, "Response from Backend was not faulty: {0}", ex2.Message);
            }
            catch (Exception ex3)
            {
                Log.Error(method, ex3.Message);
            }
            return boolResultObject;
        }

        private void PrepareVPSPutPayload(string feedback, string vehicleData, WebRequest request)
        {
            switch (feedback)
            {
                case "ABORTED_BY_ISTA":
                    {
                        VehicleFeedbackAborted payload3 = new VehicleFeedbackAborted
                        {
                            vehicleFeedbackType = feedback
                        };
                        PreparePayload(payload3, request);
                        break;
                    }
                case "FINISHED":
                    {
                        VPSFeedbackFinished payload2 = new VPSFeedbackFinished
                        {
                            vehicleFeedbackType = feedback,
                            updateStatus = vehicleData
                        };
                        PreparePayload(payload2, request);
                        break;
                    }
                case "PREPARATION_FAILED":
                    {
                        VehicleFeedbackFailed payload = new VehicleFeedbackFailed
                        {
                            vehicleFeedbackType = feedback,
                            preparationStatus = vehicleData
                        };
                        PreparePayload(payload, request);
                        break;
                    }
                default:
                    Log.Warning("useProperFeedbackStructure", "Feedback is of type {0} which cannot be used for VPS request!", feedback);
                    break;
            }
        }

        private void PreparePayload(object payload, WebRequest request)
        {
            string text;
            using (StringWriter stringWriter = new StringWriter())
            {
                JsonSerializer jsonSerializer = new JsonSerializer();
                jsonSerializer.Formatting = Formatting.Indented;
                jsonSerializer.Serialize(stringWriter, payload);
                text = stringWriter.ToString();
            }
            byte[] bytes = Encoding.UTF8.GetBytes(text);
            request.ContentLength = bytes.Length;
            using (Stream stream = request.GetRequestStream())
            {
                using (StreamWriter streamWriter = new StreamWriter(stream))
                {
                    streamWriter.Write(text);
                    streamWriter.Flush();
                }
            }
        }

        private void SetHeaders(HttpWebRequest webRequest, string vin, string status = null)
        {
            webRequest.Headers.Add("istaCaseID", InfoProvider.IstaCaseId);
            webRequest.Headers.Add("istaVersion", BMW.Rheingold.CoreFramework.CoreFramework.AssemblyVersion);
            webRequest.Headers.Add("vin", vin);
            webRequest.Headers.Add("mcpTopic", string.Empty);
        }
    }
}
