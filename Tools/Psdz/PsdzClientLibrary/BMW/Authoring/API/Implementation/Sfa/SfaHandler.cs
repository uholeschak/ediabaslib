using BMW.Authoring.API.Implementation.Sfa.Models;
using BMW.Authoring.API.Implementation.Sfa.Models.Request;
using BMW.Authoring.API.Interface.Sfa;
using BMW.Authoring.API.Interface.Sfa.Models;
using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Contracts.VehicleCommunication;
using System;
using System.Collections.Generic;
using System.Linq;
using BMW.Rheingold.CoreFramework.Contracts.Vehicle;
using BMW.Rheingold.ISTA.CoreFramework;

namespace BMW.Authoring.API.Implementation.Sfa
{
    public class SfaHandler : ISfaHandler, IHideObjectMembers
    {
        private string _host { get; set; }

        private string _system { get; set; }

        private ISfaService _sfaService { get; set; }

        private IEcuKomStatement _ecuKomStatement { get; set; }

        private IProtocolBasic _protocolBasic { get; set; }

        private IVehicle _vehicle { get; set; }

        private ILogger _logger { get; set; }

        public SfaHandler(IVehicle vehicle, string host, string system, ISfaService sfaService, IEcuKomStatement ecuKom, IProtocolBasic protocolBasic, ILogger logger)
        {
            _host = host;
            _system = system;
            _sfaService = sfaService;
            _ecuKomStatement = ecuKom;
            _logger = logger;
            _protocolBasic = protocolBasic;
            _vehicle = vehicle;
        }

        public virtual ISfaFeature CreatePsdzFeature(string hexEcuAdr, string hexEcuUid, string hexFeatureId, int enabledType, Dictionary<int, string> featureSpecificFieldList, Dictionary<SfaValidityConditionType, string> validityConditionList)
        {
            return CreatePsdzFeature(hexEcuAdr, hexEcuUid, hexFeatureId, enabledType, featureSpecificFieldList?.Select((KeyValuePair<int, string> kv) => new SfaFeatureSpecificField
            {
                Tag = kv.Key,
                Value = kv.Value
            }).ToList(), validityConditionList?.Select((KeyValuePair<SfaValidityConditionType, string> kv) => new SfaValidityCondition
            {
                CondType = kv.Key,
                Value = kv.Value
            }).ToList());
        }

        public virtual ISfaFeature CreatePsdzFeature(string hexEcuAdr, string hexEcuUid, string hexFeatureId, int enabledType, List<SfaFeatureSpecificField> featureSpecificFieldList, List<SfaValidityCondition> validityConditionList)
        {
            return new SfaFeature
            {
                DiagnosisAddress = hexEcuAdr,
                ECU_UID = hexEcuUid,
                Feature = hexFeatureId,
                EnableType = enabledType,
                FeatureSpecificFields = ((featureSpecificFieldList == null) ? new List<SfaFeatureSpecificField>() : featureSpecificFieldList),
                ValidityConditions = ((validityConditionList == null) ? new List<SfaValidityCondition>() : validityConditionList)
            };
        }

        public virtual IBoolResultObject WriteSecureTokensAutomatic(ISfaFeature sfaFeature)
        {
            IEcu ecu = _vehicle.ECU.FirstOrDefault((IEcu c) => c.ECU_ADR.Equals(sfaFeature.DiagnosisAddress, StringComparison.InvariantCultureIgnoreCase) || c.ECU_ADR.Equals(sfaFeature.DiagnosisAddress.Replace("0x", ""), StringComparison.InvariantCultureIgnoreCase));
            if (ecu == null)
            {
                _logger?.Error("WriteSecureTokensAutomatic", "Failed to find matching ecu for diagnosis address " + sfaFeature.DiagnosisAddress + " in the vehicle with VIN " + _vehicle.VIN17 + ". Cannot write secure token for feature " + sfaFeature.Feature + ". ");
                return new BoolResultObject
                {
                    Result = false,
                    ErrorCode = "ECU_NOT_FOUND",
                    Context = "WriteSecureTokensAutomatic",
                    ErrorMessage = "Failed to write secure token, no matching ecu found in the vehicle for the diagnosis address " + sfaFeature.DiagnosisAddress + ". ",
                    Time = DateTime.UtcNow
                };
            }
            SfaTokenPackageRequest request = CreateSfaTokenPackageRequest(_vehicle.VIN17, new List<ISfaFeature> { sfaFeature });
            try
            {
                SfaTokenPackageResponse sfaTokenPackageResponse = _sfaService.RequestTokenDirect(request) as SfaTokenPackageResponse;
                if (sfaTokenPackageResponse.Result)
                {
                    SfaToken sfaToken = sfaTokenPackageResponse.TokenPackage?.FirstOrDefault();
                    if (sfaToken == null)
                    {
                        _logger?.Error("WriteSecureTokensAutomatic", "No token received from SFA service for feature " + sfaFeature.Feature + " and vehicle with VIN " + _vehicle.VIN17 + ". Cannot write secure token to the vehicle. ");
                        return new BoolResultObject
                        {
                            Result = false,
                            ErrorMessage = "Failed to write secure token, no token received from SFA service. ",
                            ErrorCode = "NoToken",
                            Time = DateTime.UtcNow
                        };
                    }
                    _ecuKomStatement.ShowErrors = false;
                    _ecuKomStatement.ProtocolResults = new List<string> { ",JOB_STATUS" };
                    string certFlag = "01";
                    byte[] ecuJobRawTokenRawBytes = sfaToken.GetEcuJobRawTokenRawBytes(certFlag);
                    _logger?.Info("WriteSecureTokensAutomatic", "Writing following Token:" + sfaToken.GetHexTokenStringForEcuJob(certFlag));
                    IEcuJob ecuJob = _ecuKomStatement.Execute(ecu.ECU_GRUPPE, "STEUERN_SFA_WRITE_TOKEN", ecuJobRawTokenRawBytes, 0, _protocolBasic);
                    if (!ecuJob.IsDone() || !ecuJob.IsOkay())
                    {
                        string text = (string.IsNullOrEmpty(ecuJob.JobErrorText) ? "Unknown error" : ecuJob.JobErrorText);
                        _logger?.Error("WriteSecureTokensAutomatic", "STEUERN_SFA_WRITE_TOKEN failed, trying SFA_WRITE_TOKEN for feature " + sfaFeature.Feature + " and vehicle with VIN " + _vehicle.VIN17 + " with error: " + text);
                        ecuJob = _ecuKomStatement.Execute(ecu.ECU_GRUPPE, "SFA_WRITE_TOKEN", ecuJobRawTokenRawBytes, 0, _protocolBasic);
                        if (!ecuJob.IsDone() || !ecuJob.IsOkay())
                        {
                            text = (string.IsNullOrEmpty(ecuJob.JobErrorText) ? "Unknown error" : ecuJob.JobErrorText);
                            _logger?.Error("WriteSecureTokensAutomatic", "SFA_WRITE_TOKEN failed for feature " + sfaFeature.Feature + " and vehicle with VIN " + _vehicle.VIN17 + " with error: " + text + ". Cannot write secure token to the vehicle. ");
                            sfaTokenPackageResponse.Result = false;
                            sfaTokenPackageResponse.ErrorMessage = "Ediabas Job failed with following error: " + text;
                            sfaTokenPackageResponse.ErrorCode = "ECU_JOB_NOK";
                            sfaTokenPackageResponse.ErrorCodeInt = ecuJob.JobErrorCode;
                            sfaTokenPackageResponse.Time = DateTime.UtcNow;
                            return sfaTokenPackageResponse;
                        }
                    }
                }
                return sfaTokenPackageResponse;
            }
            catch (Exception ex)
            {
                _logger?.Error("WriteSecureTokensAutomatic", "Exception occurred while writing secure token for feature " + sfaFeature.Feature + " and vehicle with VIN " + _vehicle.VIN17 + ". Exception message: " + ex.Message + ". StackTrace: " + ex.StackTrace, ex);
                BoolResultObject boolResultObject = new BoolResultObject();
                boolResultObject.Context = "WriteSecureTokensAutomatic";
                boolResultObject.Result = false;
                boolResultObject.ErrorCode = "SFA_UNKNOWN";
                boolResultObject.ErrorMessage = "Exception occurred while writing secure token: " + ex.Message + ". StackTrace: " + ex.StackTrace + ".";
                boolResultObject.Time = DateTime.UtcNow;
                return boolResultObject;
            }
        }

        public IBoolResultObject WriteSecureTokensAutomatic(string vin, ISfaFeature sfaFeature)
        {
            return WriteSecureTokensAutomatic(sfaFeature);
        }

        public virtual ISfaTokenPackageResponse GetTokenDirect(List<ISfaFeature> sfaFeatures)
        {
            SfaTokenPackageRequest request = CreateSfaTokenPackageRequest(_vehicle.VIN17, sfaFeatures);
            return _sfaService.RequestTokenDirect(request);
        }

        public ISfaTokenPackageResponse GetTokenDirect(string vin, List<ISfaFeature> sfaFeatures)
        {
            return GetTokenDirect(sfaFeatures);
        }

        public virtual ISfaTokenPackageResponse GetNewestPackageForVehicle(bool rebuildToken)
        {
            SfaNewestPackageForVehicleRequest request = CreateSfaNewestPackageForVehicleRequest(_vehicle.VIN17, rebuildToken);
            return _sfaService.RequestNewestPackageForVehicle(request);
        }

        public ISfaTokenPackageResponse GetNewestPackageForVehicle(string vin, bool rebuildToken)
        {
            return GetNewestPackageForVehicle(rebuildToken);
        }

        public virtual SfaTokenPackageRequest CreateSfaTokenPackageRequest(string vin, List<ISfaFeature> sfaFeatures)
        {
            SfaTokenPackageRequest sfaTokenPackageRequest = CreateSfaBaseRequest<SfaTokenPackageRequest>(vin);
            sfaTokenPackageRequest.TokenRequests = new List<SfaTokenRequest>
        {
            new SfaTokenRequest
            {
                Type = SfaTokenRequestType.ecu_uid,
                Features = sfaFeatures
            }
        };
            sfaTokenPackageRequest.FeatureSetReference = null;
            return sfaTokenPackageRequest;
        }

        public virtual SfaNewestPackageForVehicleRequest CreateSfaNewestPackageForVehicleRequest(string vin, bool rebuildToken)
        {
            SfaNewestPackageForVehicleRequest sfaNewestPackageForVehicleRequest = CreateSfaBaseRequest<SfaNewestPackageForVehicleRequest>(vin);
            sfaNewestPackageForVehicleRequest.RebuildToken = rebuildToken;
            return sfaNewestPackageForVehicleRequest;
        }

        public virtual T CreateSfaBaseRequest<T>(string vin) where T : SfaBaseRequest, new()
        {
            return new T
            {
                VIN17 = vin,
                Date = DateTime.UtcNow,
                Host = _host,
                System = _system,
                MessageFormatVersion = 2
            };
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
