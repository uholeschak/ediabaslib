using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.RheingoldSessionController;
using System;

namespace BMW.Authoring.API.OBFCM
{
    public class OBFCMDataHandler : IOBFCMDataHandler, IHideObjectMembers
    {
        private readonly Lazy<Logic> logic;

        public readonly bool isSendObfcmDataForbidden;

        public readonly bool isAOSModeActive;

        public OBFCMDataHandler(IAuthoringModule module)
        {
            logic = new Lazy<Logic>(() => (Logic)module.IstaOperationLogic);
            isSendObfcmDataForbidden = module.IstaOperationLogic.IsSendOBFCMDataForbidden;
            isAOSModeActive = ConfigSettings.IsOssModeActive;
        }

        public void SendObfcmDataToBackend(LastTransmissionStatus StatusMessage, bool PrivacyConsentOBFCM, double FuelSystem_Overall_Fuel, double FuelSystem_Overall_ReferenceDistance, double FuelSystem_InChargeDepleting_Fuel, double FuelSystem_InChargeDepleting_EngineOff_ReferenceDistance, double FuelSystem_InChargeDepleting_EngineOn_ReferenceDistance, double FuelSystem_InChargeIncreasing_Fuel, double FuelSystem_InChargeIncreasing_ReferenceDistance, double ElectricEngine_Overall_GridEnergy, double ElectricEngine_Overall_ReferenceDistance, double ElectricEngine_EngineOff_GridEnergy, double ElectricEngine_EngineOff_ReferenceDistance, double EletricEngine_EngineOn_GridEnergy, double ElectricEngine_EngineOn_ReferenceDistance)
        {
            logic.Value.SendObfcmDataToBackend((int)StatusMessage, PrivacyConsentOBFCM, FuelSystem_Overall_Fuel, FuelSystem_Overall_ReferenceDistance, FuelSystem_InChargeDepleting_Fuel, FuelSystem_InChargeDepleting_EngineOff_ReferenceDistance, FuelSystem_InChargeDepleting_EngineOn_ReferenceDistance, FuelSystem_InChargeIncreasing_Fuel, FuelSystem_InChargeIncreasing_ReferenceDistance, ElectricEngine_Overall_GridEnergy, ElectricEngine_Overall_ReferenceDistance, ElectricEngine_EngineOff_GridEnergy, ElectricEngine_EngineOff_ReferenceDistance, EletricEngine_EngineOn_GridEnergy, ElectricEngine_EngineOn_ReferenceDistance, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffK"));
            Log.Info(Log.CurrentMethod(), "SendObfcmDataToBackend is triggered from TestModule.");
        }

        public bool OBFCMDataProtection()
        {
            return isSendObfcmDataForbidden;
        }

        public bool IsAOSModeActive()
        {
            return isAOSModeActive;
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
