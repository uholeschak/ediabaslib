using BMW.ISPI.IstaServices.Contract.PUK.Data;
using BMW.ISPI.TRIC.ISTA.Configuration.Constants;
using BMW.ISPI.TRIC.ISTA.Contracts.Enums;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.CoreFramework.Localization;
using BMW.Rheingold.CoreFramework.UnitConverter;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.DatabaseProvider;
using BMW.Rheingold.CoreFramework.PdfTemplateCreator;
using BMW.Rheingold.CoreFramework.Utility;
using Spire.Pdf;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;

#pragma warning disable CA2200
namespace BMW.Rheingold.CoreFramework
{
    public abstract class PdfFromTemplateCreatorBase : IPdfTemplateCreator
    {
        private string defaultTargetPath = ConfigSettings.getPathString("BMW.Rheingold.CoreFramework.PrintingXpsPath", "..\\..\\..\\Print");
        private ILogic logic;
        private static readonly ConcurrentDictionary<string, object> _fileLocks = new ConcurrentDictionary<string, object>();
        private static readonly string[] KillableProcessNames = new string[20]
        {
            "AcroRd32",
            "Acrobat",
            "iexplore",
            "chrome",
            "firefox",
            "msedge",
            "MicrosoftEdge",
            "opera",
            "brave",
            "Microsoft.Photos",
            "WWAHost",
            "FoxitReader",
            "FoxitPhantomPDF",
            "NitroPDF",
            "NitroPDFReader",
            "SumatraPDF",
            "PDFXCview",
            "PDFXEdit",
            "SlimPDF",
            "Xodo"
        };
        protected bool isMiles;
        protected string vin;
        protected string testerId;
        protected string mileage;
        protected string dealerNumber;
        protected abstract string TargetFileName { get; }
        protected abstract string TemplateFileName { get; }
        protected abstract string PukFileType { get; }
        protected abstract string PrintoutType { get; }

        public PdfFromTemplateCreatorBase(ILogic logic)
        {
            this.logic = logic;
            InitializeFields(logic.VecInfo);
        }

        protected abstract IEnumerable<PdfFieldData> GetFieldData();
        public virtual string GenerateAndSaveDocument(string targetDirectory = null)
        {
            Log.Info(Log.CurrentMethod(), "START.");
            string text = string.Empty;
            for (int i = 1; i <= 2; i++)
            {
                string targetFileName = TargetFileName;
                Log.Info(Log.CurrentMethod(), $"Attempt [{i}]. File='{targetFileName}'.");
                ProtocolServiceCode();
                IEnumerable<PdfFieldData> fieldData = GetFieldData();
                LogFieldData(fieldData);
                Dictionary<string, PdfFieldData> dictionary = fieldData.ToDictionary((PdfFieldData f) => f.Name);
                text = Path.Combine(EnsureTargetPath(targetDirectory), targetFileName);
                object orAdd = _fileLocks.GetOrAdd(text, (string _) => new object ());
                Log.Info(Log.CurrentMethod(), "Waiting for lock. File='" + targetFileName + "'.");
                lock (orAdd)
                {
                    Log.Info(Log.CurrentMethod(), "Lock acquired. File='" + targetFileName + "'.");
                    try
                    {
                        Assembly assembly = GetType().Assembly;
                        string name = assembly.GetManifestResourceNames().FirstOrDefault((string x) => x.Contains(TemplateFileName));
                        using (Stream stream = assembly.GetManifestResourceStream(name))
                        {
                            using (FileStream destination = File.Create(text))
                            {
                                stream.Seek(0L, SeekOrigin.Begin);
                                stream.CopyTo(destination);
                            }
                        }

                        using (PdfDocument pdfDocument = new PdfDocument())
                        {
                            pdfDocument.LoadFromFile(text);
                            foreach (PdfField item in (pdfDocument.Form as PdfFormWidget).FieldsWidget.List)
                            {
                                if (dictionary.ContainsKey(item.Name))
                                {
                                    PdfFieldData pdfFieldData = dictionary[item.Name];
                                    string text2 = (pdfFieldData.NeedsTranslation ? FormatedData.Localize(pdfFieldData.Value) : pdfFieldData.Value);
                                    if (pdfFieldData.NeedsColon)
                                    {
                                        text2 += ":";
                                    }

                                    SetPdfFieldValue(item, text2);
                                }
                            }

                            pdfDocument.Form.ReadOnly = true;
                            for (int num = 1; num <= 10; num++)
                            {
                                try
                                {
                                    pdfDocument.SaveToFile(text);
                                }
                                catch (IOException ex)
                                {
                                    Log.Error(Log.CurrentMethod(), $"Saving file attempt [{num}/{10}] failed. Exception: {ex.Message}");
                                    if (num == 10)
                                    {
                                        IReadOnlyList<Process> lockingProcesses = FileLockDetector.GetLockingProcesses(text);
                                        if (lockingProcesses.Any())
                                        {
                                            Log.Error(Log.CurrentMethod(), "File '" + text + "' is blocked by the processes: " + string.Join(", ", lockingProcesses.Select((Process p) => $"{p.ProcessName}({p.Id})")));
                                            if (lockingProcesses.Any((Process x) => !KillableProcessNames.Any((string value2) => x.ProcessName.IndexOf(value2, StringComparison.OrdinalIgnoreCase) >= 0)))
                                            {
                                                throw ex;
                                            }

                                            foreach (Process item2 in lockingProcesses)
                                            {
                                                Log.Warning(Log.CurrentMethod(), $"File '{text}' is used by another process: {item2.ProcessName} ({item2.Id}). This process will be terminated.");
                                                try
                                                {
                                                    item2.Kill();
                                                    Thread.Sleep(500);
                                                }
                                                catch (Exception ex2)
                                                {
                                                    throw ex2;
                                                }
                                            }
                                        }

                                        pdfDocument.SaveToFile(text);
                                    }
                                    else
                                    {
                                        Thread.Sleep(1000);
                                    }

                                    continue;
                                }

                                break;
                            }
                        }

                        UploadFilesToPuk(text);
                    }
                    catch (Exception exception)
                    {
                        Log.ErrorException(Log.CurrentMethod(), exception);
                        if (File.Exists(text))
                        {
                            try
                            {
                                File.Delete(text);
                            }
                            catch (Exception ex3)
                            {
                                Log.Error(Log.CurrentMethod(), "Failed to delete file '" + text + "' after an error occurred: " + ex3.Message);
                            }
                        }

                        text = string.Empty;
                        continue;
                    }
                    finally
                    {
                        _fileLocks.TryRemove(text, out var _);
                        Log.Info(Log.CurrentMethod(), "Lock released. File='" + targetFileName + "'.");
                    }
                }

                break;
            }

            Log.Info(Log.CurrentMethod(), "END.");
            return text;
        }

        private void ProtocolServiceCode()
        {
            string aNA05_ISTAspezDOC_nu_LF = ServiceCodes.ANA05_ISTAspezDOC_nu_LF;
            try
            {
                IFasta2Service fasta2Service = logic.Fasta2Service;
                if (fasta2Service == null)
                {
                    fasta2Service = ServiceLocator.Current.GetService<IFasta2Service>();
                }

                fasta2Service.AddServiceCode(aNA05_ISTAspezDOC_nu_LF, PrintoutType, LayoutGroup.D);
            }
            catch (Exception arg)
            {
                Log.Warning(Log.CurrentMethod(), $"Cannot protocol service code: '{aNA05_ISTAspezDOC_nu_LF}' with value: '{PrintoutType}' when creating a printout: {arg}");
            }
        }

        private void InitializeFields(Vehicle vehicle)
        {
            isMiles = !RegionInfo.CurrentRegion.IsMetric;
            mileage = GetMileageValue(vehicle);
            testerId = Environment.MachineName;
            vin = vehicle.VIN17;
        }

        private string GetMileageValue(Vehicle vehicle)
        {
            double distance = (vehicle.Gwsz.HasValue ? Convert.ToDouble(vehicle.Gwsz) : 0.0);
            if (isMiles)
            {
                distance = ConvertFromKilometersToMiles(distance);
            }

            return distance.ToMileageDisplayFormat(vehicle.Classification.IsNewFaultMemoryActive);
        }

        private double ConvertFromKilometersToMiles(double distance)
        {
            return BMW.Rheingold.CoreFramework.UnitConverter.UnitConverter.ConvertUnit(LengthUnit.Kilometer, LengthUnit.Mile, distance);
        }

        private void SetPdfFieldValue(PdfField field, string value)
        {
            if (field is PdfTextBoxFieldWidget pdfTextBoxFieldWidget)
            {
                pdfTextBoxFieldWidget.BackColor = new PdfRGBColor(Color.White);
                pdfTextBoxFieldWidget.Text = value;
            }
        }

        private void LogFieldData(IEnumerable<PdfFieldData> fieldData)
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.AppendLine("--- " + TemplateFileName + " ---");
            stringBuilder.AppendLine("");
            foreach (PdfFieldData item in fieldData.Where((PdfFieldData f) => !f.NeedsTranslation))
            {
                stringBuilder.AppendLine(item.Name + ": " + item.Value);
            }
        }

        private string EnsureTargetPath(string targetPath)
        {
            if (!string.IsNullOrEmpty(targetPath))
            {
                if (Directory.Exists(targetPath))
                {
                    return targetPath;
                }

                try
                {
                    Directory.CreateDirectory(targetPath);
                    return targetPath;
                }
                catch (Exception arg)
                {
                    Log.Warning(Log.CurrentMethod(), $"An error occured while creating the target directory: '{targetPath}'. Default directory '{defaultTargetPath}' will be used instead. The error was: {arg}");
                }
            }

            return defaultTargetPath;
        }

        private void UploadFilesToPuk(string filePath)
        {
            try
            {
                PukFile pukFile = new PukFile(filePath, "", PukFileType);
                logic.UploadFilesToPUK(new PukFile[1] { pukFile });
            }
            catch (Exception ex)
            {
                Log.Error(Log.CurrentMethod(), "Uploading file to puk failed: " + ex);
            }
        }
    }
}