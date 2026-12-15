using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace BMW.Rheingold.CoreFramework
{
    public sealed class BatteryQuickHealthCheckPdfGenerator : PdfFromTemplateCreatorBase
    {
        private readonly int batteryCapacity;

        private string caseSerialnumber;

        private readonly bool isMiniSpecialVersion;

        private BrandName brandName;

        private string templateFileName;

        protected override string TargetFileName => string.Format("{0}_BatteryQuickHealthCheck_VIN17-{1}.pdf", DateTime.Now.ToString("yyyyMMdd_HHmmss"), vin);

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

        protected override string PukFileType => "BATTERY_QUICK_HEALTH_CHECK";

        protected override string PrintoutType => "health_quick_pass";

        public BatteryQuickHealthCheckPdfGenerator(int batteryCapacity, string caseSerialnumber, bool isBev, ILogic logic, string dealerNumber)
            : base(logic)
        {
            brandName = logic.VecInfo.BrandName.GetValueOrDefault();
            this.caseSerialnumber = caseSerialnumber;
            this.batteryCapacity = batteryCapacity;
            base.dealerNumber = dealerNumber;
            isMiniSpecialVersion = IsMiniSpecialVersion(isBev, logic.VecInfo.Ereihe, brandName);
        }

        protected override IEnumerable<PdfFieldData> GetFieldData()
        {
            string value = DateTime.Now.ToString("g");
            string value2 = (isMiniSpecialVersion ? "#BatteryQuickHealthCheck.DisclaimerBottomMiniBev" : "#BatteryQuickHealthCheck.DisclaimerBottom");
            return new List<PdfFieldData>
        {
            new PdfFieldData("date", value, needsColon: false),
            new PdfFieldData("casenumber", caseSerialnumber, needsColon: false),
            new PdfFieldData("userid_label", "#BatteryHealthPass.UserId", needsColon: true),
            new PdfFieldData("userid", dealerNumber + " / " + testerId, needsColon: false),
            new PdfFieldData("mileage_registration", mileage + " " + (isMiles ? "miles" : "km"), needsColon: false),
            new PdfFieldData("vin", vin, needsColon: false),
            new PdfFieldData("vin_label", "#BatteryHealthPass.VehicleId", needsColon: true),
            new PdfFieldData("date_label", "#BatteryHealthPass.Date", needsColon: true),
            new PdfFieldData("casenumber_label", "#BatteryHealthPass.CaseNumber", needsColon: true),
            new PdfFieldData("mileage_registration_label", "#BatteryHealthPass.Mileage", needsColon: true),
            new PdfFieldData("batcapacity_label", "#BatteryHealthPass.BatteryCapacity", needsColon: true),
            new PdfFieldData("stamp_label", "#BatteryHealthPass.Stamp", needsColon: true),
            new PdfFieldData("batcapacity", $"{batteryCapacity}%", needsColon: false),
            new PdfFieldData("disclaimer", value2, needsColon: false),
            new PdfFieldData("top_note", "#BatteryQuickHealthCheck.TopNote", needsColon: false)
        };
        }

        private bool IsMiniSpecialVersion(bool isBev, string ereihe, BrandName brand)
        {
            ereihe = ereihe.ToUpper();
            Regex regex = new Regex("j0\\d$", RegexOptions.IgnoreCase);
            if (brand == BrandName.MINIPKW)
            {
                if (!isBev || !(ereihe == "F56"))
                {
                    return regex.IsMatch(ereihe);
                }
                return true;
            }
            return false;
        }

        private string GetPdfTemplateFromBrandName(BrandName brandName)
        {
            switch (brandName)
            {
                case BrandName.BMWi:
                    return "battery_health_quick_bmwi.pdf";
                case BrandName.MINIPKW:
                    return "battery_health_quick_mini.pdf";
                case BrandName.ROLLSROYCEPKW:
                    return "battery_health_quick_rr.pdf";
                default:
                    return "battery_health_quick_bmw.pdf";
            }
        }
    }
}
