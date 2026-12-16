using System;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.ISPI.TRIC.ISTA.Contracts.Models;
using BMW.ISPI.TRIC.ISTA.Contracts.Models.SeamLM2;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts.Programming;
using BMW.Rheingold.InfoProvider.WebcallSpy;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using BMW.Rheingold.InfoProvider.SeamLM2.Services;

namespace BMW.Rheingold.InfoProvider.SeamLM2
{
    public class SeamLM2ProcessorImpl : WebcallProcessor<SeamLM2ProcessorImpl>, ISeamLM2ProcessorImpl
    {
        private readonly string[] urls;

        private readonly NetworkCredential networkCredentials;

        private static Dictionary<string, SeamLM2DemandByCategoryResponse> cachedSeamLM2Demands = new Dictionary<string, SeamLM2DemandByCategoryResponse>();

        public SeamLM2ProcessorImpl(IBackendCallsWatchDog watchDogIn)
            : base(watchDogIn, 0)
        {
            try
            {
                InfoProvider.GetNetworkCredentialsAndUrls(BackendServiceType.SeamLM2DemandByCategory, out networkCredentials, out urls);
            }
            catch (Exception arg)
            {
                Log.Warning("SeamLM2Processor", $"Unable to retrieve network credentials: {arg}");
                networkCredentials = null;
            }
        }

        public BackendData<SeamLM2DemandByCategoryResponse> GetDemandsByVinAndDemandCategory(string vin, string demandCategory)
        {
            if (!ValidateRequestData(vin, demandCategory))
            {
                return null;
            }
            try
            {
                string key = vin + "_" + demandCategory;
                if (!cachedSeamLM2Demands.TryGetValue(key, out var value))
                {
                    string text = urls.FirstOrDefault();
                    if (!string.IsNullOrEmpty(text))
                    {
                        string url = CreateFullUrl(text, vin, demandCategory);
                        WebCallResponse<string> webCallResponse = ExecuteWebCall((SeamLM2RestWS serviceClient) => serviceClient.GetDemandsByVinAndDemandCategory(), url, networkCredentials, BackendServiceType.SeamLM2DemandByCategory, preAuthenticate: true, doLogging: false, -1, -1, "GetDemandsByVinAndDemandCategory");
                        if (webCallResponse.IsSuccessful)
                        {
                            SeamLM2DemandByCategoryResponse seamLM2DemandByCategoryResponse = DeserializeDemandsByVinByCategory(webCallResponse.Response);
                            if (seamLM2DemandByCategoryResponse != null)
                            {
                                cachedSeamLM2Demands.Add(key, seamLM2DemandByCategoryResponse);
                                return new BackendData<SeamLM2DemandByCategoryResponse>
                                {
                                    Status = BackendStatus.Success,
                                    Data = seamLM2DemandByCategoryResponse
                                };
                            }
                            return new BackendData<SeamLM2DemandByCategoryResponse>
                            {
                                Status = BackendStatus.SuccessNoData
                            };
                        }
                        if (webCallResponse.HttpStatus == HttpStatusCode.NotFound)
                        {
                            return new BackendData<SeamLM2DemandByCategoryResponse>
                            {
                                Status = BackendStatus.SuccessNoData
                            };
                        }
                        return new BackendData<SeamLM2DemandByCategoryResponse>
                        {
                            Status = BackendStatus.Error
                        };
                    }
                }
                return new BackendData<SeamLM2DemandByCategoryResponse>
                {
                    Status = BackendStatus.Success,
                    Data = value
                };
            }
            catch (Exception ex)
            {
                Log.Error("SeamLM2Processor.GetDemandsByVinAndDemandCategory", "Failed to retrieve data from SeamLM2.0 backend.", ex);
                return null;
            }
        }

        private string CreateFullUrl(string url, string vin, string demandCategory)
        {
            return string.Format(url, vin, demandCategory);
        }

        private bool ValidateRequestData(string vin, string demandCategory)
        {
            if (urls == null)
            {
                Log.Warning("SeamLM2Processor.GetDemandsByVinAndDemandCategory", "URLS are empty.");
                return false;
            }
            if (string.IsNullOrEmpty(vin) || (vin.Length != 7 && vin.Length != 17))
            {
                Log.Warning("SeamLM2Processor.GetDemandsByVinAndDemandCategory", "VIN17 was invalid");
                return false;
            }
            if (string.IsNullOrWhiteSpace(demandCategory))
            {
                Log.Warning("SeamLM2Processor.GetDemandsByVinAndDemandCategory", "There is no Demand category.");
                return false;
            }
            return true;
        }

        private SeamLM2DemandByCategoryResponse DeserializeDemandsByVinByCategory(string jsonContent)
        {
            if (string.IsNullOrEmpty(jsonContent))
            {
                return null;
            }
            if (jsonContent.Contains("errorId") || jsonContent.Contains("errorMessage"))
            {
                return null;
            }
            return JsonConvert.DeserializeObject<SeamLM2DemandByCategoryResponse>(jsonContent);
        }
    }
}
