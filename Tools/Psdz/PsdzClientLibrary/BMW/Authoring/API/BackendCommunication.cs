using BMW.Authoring.API.CalibrationValues;
using BMW.Authoring.API.Interface.BatteryService;
using BMW.Authoring.API.Interface.HighVoltageBattery;
using BMW.Authoring.API.Interface.SeamLM2Demand;
using BMW.Authoring.API.OBFCM;
using BMW.Authoring.API.ServiceDemand;
using BMW.Authoring.API.ServiceRide;
using BMW.Authoring.API.TVV;
using BMW.Authoring.API.VPS;
using BMW.Authoring.API.VTG;
using BMW.Rheingold.RheingoldSessionController;
using System;
using BMW.Authoring.API.Implementation.HighVoltageBattery;
using BMW.Authoring.API.Implementation.SeamLM2Demand;
using BMW.ISPI.IstaServices.Client;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.InfoProvider.CalibrationValue;
using BMW.Rheingold.InfoProvider.HighVoltageBatteryPass;
using BMW.Rheingold.InfoProvider.HighVoltageBatteryPass.Factories;
using BMW.Rheingold.InfoProvider.KAI;
using BMW.Rheingold.InfoProvider.SeamLM2;
using BMW.Rheingold.InfoProvider.SVMD;
using BMW.Rheingold.InfoProvider.VPSProvisioning;
using BMW.Rheingold.InfoProvider.VPSProvisioning.Factories;

namespace BMW.Authoring.API
{
    public sealed class BackendCommunication : IBackendCommunication, IHideObjectMembers
    {
        private OBFCMDataHandler oBFCMDataHandler;

        private VtgDataHandler vtgDataHandler;

        private readonly Lazy<Logic> logic;

        private IAuthoringModule authoringModule;

        private TvvDataHandler objTvvDataHandler;

        private VPSDataHandler vpsDataHandler;

        private IServiceDemandDataHandler serviceDemandDataHandler;

        private IServiceRideDataHandler serviceRideDataHandler;

        private SeamLM2BatteryDataHandler seamLM2BatteryDataHandler;

        private HighVoltageBatteryDataHandler highVoltageBatteryDataHandler;

        public BackendCommunication(IAuthoringModule module)
        {
            authoringModule = module;
            logic = new Lazy<Logic>(() => (Logic)module.IstaOperationLogic);
        }

        public IRotorOffsetValues BikeEEngineRotorOffsetValues_Get(string serialNumber)
        {
            CalibrationValuesResult rotorOffsetValue = logic.Value.GetRotorOffsetValue(serialNumber);
            return new RotorOffsetValues(rotorOffsetValue.RotorOffsetAMRvalue, rotorOffsetValue.RotorOffsetAMRchecksum, rotorOffsetValue.RotorOffsetGMRvalue, rotorOffsetValue.RotorOffsetGMRchecksum, rotorOffsetValue.RequestResult);
        }

        public IOBFCMDataHandler GetOBFCMDataHandler()
        {
            return oBFCMDataHandler ?? (oBFCMDataHandler = new OBFCMDataHandler(authoringModule));
        }

        public IApiResult SendCustomerSimDataToBackend(string eid, string imei, string euicc)
        {
            //[-] return new ApiResult(new CeSIMProcessorImpl(logic.Value.BackendCallWatchDog).SendCeSIMDataToBackend(authoringModule.Vehicle.VIN17, eid, imei, euicc));
            //[+] return new ApiResult();
            return new ApiResult();
        }

        public IVtgDataHandler GetVtgDataHandler()
        {
            return vtgDataHandler ?? (vtgDataHandler = new VtgDataHandler(authoringModule));
        }

        public ITvvDataHandler GetTvvDataHandler()
        {
            SVMDProcessorService svmdProcessorService = new SVMDProcessorService(new SVMDProcessorImpl(logic.Value.BackendCallWatchDog));
            return objTvvDataHandler ?? (objTvvDataHandler = new TvvDataHandler(authoringModule, svmdProcessorService));
        }

        public IServiceDemandDataHandler GetServiceDemandDataHandler()
        {
            return serviceDemandDataHandler ?? (serviceDemandDataHandler = new ServiceDemandDataHandler(authoringModule));
        }

        public IServiceRideDataHandler GetServiceRideDataHandler()
        {
            IstaPukServiceClient istaPukService = new IstaPukServiceClient();
            KAIProcessor kaiProcessorArg = new KAIProcessor(new KAIProcessorImpl(logic.Value.BackendCallWatchDog));
            return serviceRideDataHandler ?? (serviceRideDataHandler = new ServiceRideDataHandler(authoringModule, kaiProcessorArg, istaPukService));
        }

        public IVPSDataHandler GetVPSDataHandler()
        {
            IVPSProcessorService service = VPSProcessorServiceFactory.Create(VPSProvisioningProcessorImplFactory.Create(logic.Value.BackendCallWatchDog));
            return vpsDataHandler ?? (vpsDataHandler = new VPSDataHandler(authoringModule, service));
        }

        [Obsolete("Please use GetSeamLM2BatteryDataHandler. This can be removed in ISTA Version 4.60")]
        public IBatteryHandler GetBatteryDataHandler()
        {
            throw new Exception("Please use GetSeamLM2BatteryDataHandler");
        }

        public ISeamLM2BatteryDataHandler GetSeamLM2BatteryDataHandler()
        {
            SeamLM2Processor seamLM2ProcessorIn = new SeamLM2Processor(new SeamLM2ProcessorImpl(logic.Value.BackendCallWatchDog));
            return seamLM2BatteryDataHandler ?? (seamLM2BatteryDataHandler = new SeamLM2BatteryDataHandler(authoringModule, seamLM2ProcessorIn));
        }

        public IHighVoltageBatteryDataHandler GetHighVoltageBatteryDataHandler()
        {
            IHighVoltageBatteryProcessor hightVoltageBattery = HighVoltageBatteryProcessorFactory.Create(logic.Value.BackendCallWatchDog);
            return highVoltageBatteryDataHandler ?? (highVoltageBatteryDataHandler = new HighVoltageBatteryDataHandler(authoringModule, hightVoltageBattery));
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
