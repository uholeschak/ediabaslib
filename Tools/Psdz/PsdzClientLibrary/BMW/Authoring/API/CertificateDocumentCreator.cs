using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.RheingoldSessionController;
using System;
using BMW.Rheingold.Diagnostics.Common;

namespace BMW.Authoring.API
{
    public class CertificateDocumentCreator : ICertificateDocumentCreator, IHideObjectMembers
    {
        private readonly Lazy<Logic> logic;

        private readonly BMW.Authoring.Session.IDealerData dealerData;

        public CertificateDocumentCreator(IAuthoringModule module, BMW.Authoring.Session.IDealerData dealerData)
        {
            logic = new Lazy<Logic>(() => (Logic)module.IstaOperationLogic);
            this.dealerData = dealerData;
        }

        public string CreateBatteryHealthPass(string caseCondition, int batteryCapacity, string caseSerialnumber)
        {
            bool isPhev = logic.Value.VecInfo.IsPhev();
            return new BatteryHealthPassPdfGenerator(caseCondition, batteryCapacity, caseSerialnumber, isPhev, logic.Value, dealerData.Händlernummer).GenerateAndSaveDocument();
        }

        public string CreateBatteryQuickHealthCheck(int batteryCapacity, string caseSerialnumber)
        {
            bool isBev = logic.Value.VecInfo.IsBev();
            return new BatteryQuickHealthCheckPdfGenerator(batteryCapacity, caseSerialnumber, isBev, logic.Value, dealerData.Händlernummer).GenerateAndSaveDocument();
        }

        public string CreateChargingCablePass(ITextLocator customerMode2, ITextLocator customer_Flex, ITextLocator customer_Mode3, ITextLocator workshop_Mode2, ITextLocator workshop_Flex, ITextLocator workshop_Mode3)
        {
            return new ChargingCablePassPdfGenerator(customerMode2, customer_Flex, customer_Mode3, workshop_Mode2, workshop_Flex, workshop_Mode3, logic.Value, dealerData.Händlernummer).GenerateAndSaveDocument();
        }

        [Obsolete("CreateEdrDataPwDocument is obsolete.", false)]
        public string CreateEdrDataPwDocument(string password)
        {
            return string.Empty;
        }

        public string CreateHvComponentCertificate(string serialNumber, bool result, string testType)
        {
            return new HvCertificatePdfGenerator(logic.Value, serialNumber, result, logic.Value.OperationStartTime, testType).GenerateAndSaveDocument();
        }

        Type IHideObjectMembers.GetType()
        {
            return GetType();
        }
    }
}
