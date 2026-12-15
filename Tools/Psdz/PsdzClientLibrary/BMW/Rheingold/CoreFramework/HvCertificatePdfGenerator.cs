using System;
using System.Collections.Generic;
using System.IO;
using BMW.Rheingold.CoreFramework.DatabaseProvider;

namespace BMW.Rheingold.CoreFramework
{
    public class HvCertificatePdfGenerator : PdfFromTemplateCreatorBase
    {
        private const string SupportEmailAddress = "service.powertrain@bmw.com";

        private const string ImibLogLocaation = "'C:\\ProgramData\\BMW\\ISPI\\logs\\isvm\\imib_ma\\[date]_[time]_[device]_[plugin_version].log'";

        private readonly string serialNumber;

        private readonly DateTime startTime;

        private readonly bool result;

        private readonly Vehicle vehicle;

        private readonly string testType;

        protected override string TargetFileName => string.Format("{0}_HV_TEST_RESULT_{1}.pdf", DateTime.Now.ToString("yyyyMMdd_HHmmss"), serialNumber);

        protected override string TemplateFileName => "HV_Certificate.pdf";

        protected override string PukFileType => "HV_CERTIFICATE";

        protected override string PrintoutType => "hv";

        public HvCertificatePdfGenerator(ILogic logic, string serialNumber, bool result, DateTime startTime, string testType)
            : base(logic)
        {
            this.serialNumber = serialNumber;
            this.startTime = startTime;
            this.result = result;
            vehicle = logic.VecInfo;
            this.testType = testType;
        }

        protected override IEnumerable<PdfFieldData> GetFieldData()
        {
            return new List<PdfFieldData>
        {
            new PdfFieldData("Title", "#ISTAHV.CertificateTitle", needsColon: false),
            new PdfFieldData("batterytype_label", "#ISTAHV.BatteryType", needsColon: true),
            new PdfFieldData("serialnumber_label", "#ISTAHV.SerialNumber", needsColon: true),
            new PdfFieldData("datetime_label", "#ISTAHV.DateAndTime", needsColon: true),
            new PdfFieldData("testresult_label", "#ISTAHV.Result", needsColon: true),
            new PdfFieldData("batterytype", vehicle.ElektrischeReichweite ?? "SE016", needsColon: false),
            new PdfFieldData("serialnumber", serialNumber, needsColon: false),
            new PdfFieldData("datetime", startTime.ToString("dd.MM.yyyy HH:mm:ss"), needsColon: false),
            new PdfFieldData("testtype_label", "#ISTAHV.TestType", needsColon: true),
            new PdfFieldData("testtype", testType, needsColon: false),
            new PdfFieldData("testresult", result ? "#ISTAHV.TestSuccess" : "#ISTAHV.TestFailure", needsColon: false),
            new PdfFieldData("1", "#ISTAHV.CertificateLatestVersion", needsColon: false),
            new PdfFieldData("2", "#ISTAHV.CertificateLogLocation", needsColon: true),
            new PdfFieldData("3", "#ISTAHV.CertificateLogLocationDiagnosis", needsColon: true),
            new PdfFieldData("4", GetIstaLogLocation(), needsColon: false),
            new PdfFieldData("5", "#ISTAHV.CertificateLogLocationImib", needsColon: true),
            new PdfFieldData("6", "'C:\\ProgramData\\BMW\\ISPI\\logs\\isvm\\imib_ma\\[date]_[time]_[device]_[plugin_version].log'", needsColon: false),
            new PdfFieldData("7", "#ISTAHV.CertificateSupportEmail", needsColon: true),
            new PdfFieldData("8", "service.powertrain@bmw.com", needsColon: false),
            new PdfFieldData("9", "#ISTAHV.CertificateFinalNote", needsColon: false)
        };
        }

        private string GetIstaLogLocation()
        {
            string pathString = ConfigSettings.getPathString("BMW.Rheingold.Logging.Directory", ".\\Logs");
            string text = (Path.IsPathRooted(pathString) ? pathString : Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, pathString)));
            return "'" + text + "'";
        }
    }
}
