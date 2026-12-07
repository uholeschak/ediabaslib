using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.ISTA.CoreFramework;
using BMW.Rheingold.Measurement.Common;
using BMW.Rheingold.Measurement.Common.Contract;
using BMW.Rheingold.Measurement.Common.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace BMW.Rheingold.Module.ISTA
{
    internal class OsziServiceDlgImpl : ServiceDlgImplBase<OsziServiceDlgModel>
    {
        private ParameterContainer outParameter = new ParameterContainer();

        private ITextLocator txtParam;

        private IAction<IUiDialog> fastaUiDialog;

        private readonly IDsoManager manager;

        public OsziServiceDlgImpl(ParameterContainer inParam)
            : base(inParam)
        {
            SetNextButtonEnabled(value: true);
            base.MeasurementLauncher.ReserveMeasurementDevice();
            manager = base.MeasurementLauncher.CreateAndInitializeDso();
            if (FastaProtocoler == null)
            {
                Log.Error("OsziServiceDlgImpl.ctor", "FASTA protocoling not possible.");
            }
            RetrieveInParameter(inParam);
            Log.Info("OsziServiceDlgImpl.OsziServiceDlg()", "finished. txtParam was: {0}", txtParam);
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            if ("InitializeDialog".Equals(method))
            {
                outParameter = outParam;
                InitDialog(inParam, inoutParam);
                WaitForContinue();
            }
        }

        private void RetrieveInParameter(ParameterContainer InParameters)
        {
            txtParam = InParameters.getParameter("txtParam") as ITextLocator;
            if (txtParam != null)
            {
                base.Model.PriorText = GetContent(txtParam.TextContent);
            }
            MeasuringConfigurationAdapter measuringConfigurationAdapter = new MeasuringConfigurationAdapter(InParameters.getParameter("DSCConfig") as ConfigurationContainer);
            if (measuringConfigurationAdapter != null)
            {
                MeasuringConfigurationType configuration = measuringConfigurationAdapter.ParseParametrization();
                base.Model.Configuration = configuration;
            }
            else
            {
                Log.Info("OsziServiceDlgImpl.RetrieveInParameter()", "InParameter DSCConfig is null.");
            }
        }

        public ParameterContainer FinishDialog(ParameterContainer inoutParam)
        {
            return outParameter;
        }

        private void InitDialog(ParameterContainer inParam, ParameterContainer inoutParam)
        {
            string methodName = inParam.getParameter("methodname") as string;
            if (FastaProtocoler != null)
            {
                fastaUiDialog = FastaProtocoler.CreateAndAddUiDialogFromServiceProgram("OsziServiceDlg", methodName);
                IList<LocalizedText> textForUI = txtParam.TextContent.GetTextForUI(logic.Lang);
                fastaUiDialog.SpecialAction.CreateAndAddMessageText(textForUI);
            }
            else
            {
                Log.Error("OsziServiceDlgImpl.InitDialog()", "FASTA not available.");
            }
        }

        private bool WaitForContinue()
        {
            bool result = false;
            try
            {
                SetNextButtonEnabled(value: true);
                WaitForContinueButton(-1);
                result = true;
            }
            catch (Exception exception)
            {
                Log.WarningException("OsziServiceDlg.WaitForContinue()", exception);
            }
            finally
            {
                if (fastaUiDialog != null)
                {
                    List<LocalizedText> list = new List<LocalizedText>();
                    list.AddRange(logic.Lang.Select((string x) => new LocalizedText("timeout reached", x)));
                    fastaUiDialog.SpecialAction.AddAnswer(list, null);
                    fastaUiDialog.EndTime = DateTime.Now;
                }
                else
                {
                    Log.Error("OsziServiceDlg.WaitForContinue()", "FASTA 2 is not available.");
                }
                manager.InterruptCalibration();
                manager.Shutdown();
                SetOutParameter();
            }
            return result;
        }

        private void SetOutParameter()
        {
            DsoChannel[] dsoChannel = manager.Model.DsoChannel;
            int num = 2;
            IEnumerable<float>[] array = new IEnumerable<float>[num];
            for (int i = 0; i < num; i++)
            {
                if (dsoChannel[i + 1].PhysicalData.Count > 0)
                {
                    array[i] = dsoChannel[i + 1].PhysicalData;
                }
                else if (dsoChannel[i + 1].PhysicalAreaData.Count > 0)
                {
                    array[i] = dsoChannel[i + 1].PhysicalAreaData.Select((MinMaxValue x) => x.Max);
                }
                else
                {
                    array[i] = new float[0];
                }
            }
            outParameter.setParameter("ERROR", array[0].Count() == 0 && array[1].Count() == 0);
            outParameter.setParameter("TimeStamp", DateTime.Now.Ticks);
            outParameter.setParameter("CH1ValueCount", Convert.ToUInt32(array[0].Count()));
            outParameter.setParameter("CH1Values", ((IEnumerable<float>)dsoChannel[1].NormalizedData).Select((Func<float, double>)((float x) => x)).ToArray());
            outParameter.setParameter("CH1PhysicalValues", array[0].Select((Func<float, double>)((float x) => x)).ToArray());
            outParameter.setParameter("CH2ValueCount", Convert.ToUInt32(array[1].Count()));
            outParameter.setParameter("CH2Values", ((IEnumerable<float>)dsoChannel[2].NormalizedData).Select((Func<float, double>)((float x) => x)).ToArray());
            outParameter.setParameter("CH2PhysicalValues", array[1].Select((Func<float, double>)((float x) => x)).ToArray());
        }
    }
}
