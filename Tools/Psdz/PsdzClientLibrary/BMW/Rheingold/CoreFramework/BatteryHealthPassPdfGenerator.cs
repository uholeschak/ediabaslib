using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Localization;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework
{
    public sealed class BatteryHealthPassPdfGenerator : PdfFromTemplateCreatorBase
    {
        private bool isPhevVehicle;

        private int batteryCapacity;

        private string caseCondition;

        private string caseSerialnumber;

        private string templateFileName;

        private BrandName brandName;

        protected override string TargetFileName => string.Format("{0}_BatteryPass_VIN17-{1}.pdf", DateTime.Now.ToString("yyyyMMdd_HHmmss"), vin);

        protected override string TemplateFileName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(templateFileName))
                {
                    templateFileName = GetPdfTemplateFromBrandName(brandName);
                }
                return templateFileName;
            }
        }

        protected override string PukFileType => "BATTERY_HEALTH_PASS";

        protected override string PrintoutType => "health";

        public BatteryHealthPassPdfGenerator(string caseCondition, int batteryCapacity, string caseSerialnumber, bool isPhev, ILogic logic, string dealerNumber)
            : base(logic)
        {
            brandName = logic.VecInfo.BrandName.GetValueOrDefault();
            this.caseCondition = caseCondition;
            this.caseSerialnumber = caseSerialnumber;
            this.batteryCapacity = batteryCapacity;
            isPhevVehicle = isPhev;
            base.dealerNumber = dealerNumber;
        }

        protected override IEnumerable<PdfFieldData> GetFieldData()
        {
            string text = DateTime.Now.ToString("g");
            return new List<PdfFieldData>
        {
            new PdfFieldData("date", text, needsColon: false),
            new PdfFieldData("casenumber", caseSerialnumber, needsColon: false),
            new PdfFieldData("casecondition", caseCondition, needsColon: false),
            new PdfFieldData("checksum", CreateChecksum(text, caseSerialnumber, caseCondition, testerId, mileage, vin), needsColon: false),
            new PdfFieldData("userid_label", "#BatteryHealthPass.UserId", needsColon: true),
            new PdfFieldData("userid", dealerNumber + " / " + testerId, needsColon: false),
            new PdfFieldData("mileage_registration", mileage + " " + (isMiles ? "miles" : "km"), needsColon: false),
            new PdfFieldData("vin", vin, needsColon: false),
            new PdfFieldData("vin_label", "#BatteryHealthPass.VehicleId", needsColon: true),
            new PdfFieldData("date_label", "#BatteryHealthPass.Date", needsColon: true),
            new PdfFieldData("casenumber_label", "#BatteryHealthPass.CaseNumber", needsColon: true),
            new PdfFieldData("casecondition_label", "#BatteryHealthPass.CaseCondition", needsColon: true),
            new PdfFieldData("checksum_label", "#BatteryHealthPass.Checksum", needsColon: true),
            new PdfFieldData("mileage_registration_label", "#BatteryHealthPass.Mileage", needsColon: true),
            new PdfFieldData("batcapacity_label", "#BatteryHealthPass.BatteryCapacity", needsColon: true),
            new PdfFieldData("stamp_label", "#BatteryHealthPass.Stamp", needsColon: true),
            new PdfFieldData("batcapacity", $"{batteryCapacity}%", needsColon: false),
            new PdfFieldData("disclaimer", GetDisclaimerValue() ?? "", needsColon: false)
        };
        }

        private string GetDisclaimerValue()
        {
            string fmtStrId = (isPhevVehicle ? "#BatteryHealthPass.DisclaimerRight_phev" : "#BatteryHealthPass.DisclaimerRight");
            return string.Format("{0}\n{1}", FormatedData.Localize("#BatteryHealthPass.DisclaimerLeft"), FormatedData.Localize(fmtStrId));
        }

        private string CreateChecksum(string date, string caseSerialnumber, string caseCondition, string testerID, string mileage, string vin)
        {
            string text = date + caseSerialnumber + caseCondition + testerID + mileage + vin;
            int num = 0;
            string text2 = text;
            foreach (char c in text2)
            {
                num += c;
            }
            return num.ToString();
        }

        private string GetPdfTemplateFromBrandName(BrandName brandName)
        {
            switch (brandName)
            {
                case BrandName.BMWi:
                    return "battery_healt_roh_bmwi.pdf";
                case BrandName.MINIPKW:
                    return "battery_healt_roh_mini.pdf";
                case BrandName.ROLLSROYCEPKW:
                    return "battery_healt_roh_rr.pdf";
                default:
                    return "battery_healt_roh_bmw.pdf";
            }
        }
    }
}
