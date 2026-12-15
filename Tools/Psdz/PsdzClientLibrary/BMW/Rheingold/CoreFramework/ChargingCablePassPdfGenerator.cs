using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Contracts;
using System;
using System.Collections.Generic;

namespace BMW.Rheingold.CoreFramework
{
    public sealed class ChargingCablePassPdfGenerator : PdfFromTemplateCreatorBase
    {
        private ITextLocator customerMode2;

        private ITextLocator customerFlex;

        private ITextLocator customerMode3;

        private ITextLocator workshopMode2;

        private ITextLocator workshopFlex;

        private ITextLocator workshopMode3;

        private BrandName brandName;

        protected override string TargetFileName => string.Format("{0}_ChargingCheck_VIN17-{1}.pdf", DateTime.Now.ToString("yyyyMMdd_HHmmss"), vin);

        protected override string TemplateFileName => GetPdfTemplateFromBrandName(brandName);

        protected override string PukFileType => "CHARING_CABLE_PASS";

        protected override string PrintoutType => "cable";

        public ChargingCablePassPdfGenerator(ITextLocator customerMode2, ITextLocator customerFlex, ITextLocator customerMode3, ITextLocator workshopMode2, ITextLocator workshopFlex, ITextLocator workshopMode3, ILogic logic, string dealerNumber)
            : base(logic)
        {
            brandName = logic.VecInfo.BrandName.GetValueOrDefault();
            this.customerMode2 = customerMode2;
            this.customerFlex = customerFlex;
            this.customerMode3 = customerMode3;
            this.workshopMode2 = workshopMode2;
            this.workshopFlex = workshopFlex;
            this.workshopMode3 = workshopMode3;
            base.dealerNumber = dealerNumber;
        }

        protected override IEnumerable<PdfFieldData> GetFieldData()
        {
            return new List<PdfFieldData>
        {
            new PdfFieldData("Tester", "#HCCC.Dealernumber", needsColon: true),
            new PdfFieldData("TesterValue", dealerNumber + " / " + testerId, needsColon: false),
            new PdfFieldData("Fahrzeug", "#HCCC.VIN", needsColon: true),
            new PdfFieldData("FahrzeugValue", vin, needsColon: false),
            new PdfFieldData("Datum", "#BatteryHealthPass.Date", needsColon: true),
            new PdfFieldData("DatumValue", DateTime.Now.ToString(), needsColon: false),
            new PdfFieldData("Km", "#HCCC.Mileage", needsColon: true),
            new PdfFieldData("KmValue", mileage + " " + (isMiles ? "miles" : "km"), needsColon: false),
            new PdfFieldData("KundeTitle", "#HCCC.KundeTitle", needsColon: false),
            new PdfFieldData("Kzuhause", "#HCCC.Zuhause", needsColon: false),
            new PdfFieldData("KzuhauseValue", customerMode2.ToString(), needsColon: false),
            new PdfFieldData("KAdapter", "#HCCC.Adapter", needsColon: false),
            new PdfFieldData("KAdapterValue", customerFlex.ToString(), needsColon: false),
            new PdfFieldData("Koffentlich", "#HCCC.Public", needsColon: false),
            new PdfFieldData("KoffentlichValue", customerMode3.ToString(), needsColon: false),
            new PdfFieldData("WerkstattTitle", "#HCCC.WerkstattTitle", needsColon: false),
            new PdfFieldData("Wzuhause", "#HCCC.Zuhause", needsColon: false),
            new PdfFieldData("WzuhauseValue", workshopMode2.ToString(), needsColon: false),
            new PdfFieldData("WAdapter", "#HCCC.Adapter", needsColon: false),
            new PdfFieldData("WAdapterValue", workshopFlex.ToString(), needsColon: false),
            new PdfFieldData("Woffentlich", "#HCCC.Woffentlich", needsColon: false),
            new PdfFieldData("WoffentlichValue", workshopMode3.ToString(), needsColon: false),
            new PdfFieldData("Disclamer1", "#HCCC.Discalmer1", needsColon: false),
            new PdfFieldData("Disclamer3", "#HCCC.Disclamer3", needsColon: false),
            new PdfFieldData("Disclamer3Title", "#HCCC.Disclamer3Title", needsColon: false),
            new PdfFieldData("Disclamer4Title", "#HCCC.Disclamer4Title", needsColon: false),
            new PdfFieldData("Disclamer4", "#HCCC.Disclamer4", needsColon: false),
            new PdfFieldData("Disclamer2", "#HCCC.Disclamer2", needsColon: false),
            new PdfFieldData("Title", "#HCCC.Title", needsColon: false)
        };
        }

        private string GetPdfTemplateFromBrandName(BrandName brandName)
        {
            switch (brandName)
            {
                case BrandName.BMWi:
                    return "BMWiChargingCheck.pdf";
                case BrandName.MINIPKW:
                    return "MINIChargingCheck.pdf";
                default:
                    return "BMWChargingCheck.pdf";
            }
        }
    }
}
