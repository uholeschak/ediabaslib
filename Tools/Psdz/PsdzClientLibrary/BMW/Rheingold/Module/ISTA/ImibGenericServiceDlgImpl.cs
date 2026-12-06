using BMW.Rheingold.CoreFramework;
using BMW.Rheingold.CoreFramework.Contracts;
using BMW.Rheingold.CoreFramework.Contracts.FASTA;
using BMW.Rheingold.Measurement.Common;
using BMW.Rheingold.Measurement.Common.Contract;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BMW.Rheingold.Measurement;

namespace BMW.Rheingold.Module.ISTA
{
    internal class ImibGenericServiceDlgImpl : ServiceDlgImplBase<ImibGenericServiceDlgModel>
    {
        private enum Responsible
        {
            DFDB,
            ISPI
        }

        private DateTime startTime;
        private IProtocolBasic fasta;
        private ITextLocator errorText;
        public ImibGenericServiceDlgImpl(ParameterContainer inParam) : base(inParam)
        {
            Initialize(inParam);
        }

        private void Initialize(ParameterContainer inParam)
        {
            fasta = RetrieveFasta(inParam);
        }

        private void CreateText(string eventCode, Responsible responsible)
        {
            string method = Log.CurrentMethod();
            __TextParameter[] paramArray = new __TextParameter[1]
            {
                new __TextParameter("EventCode", eventCode)
            };
            errorText = null;
            switch (responsible)
            {
                case Responsible.DFDB:
                    try
                    {
                        errorText = __Text("20000174805421", paramArray);
                    }
                    catch (Exception exception2)
                    {
                        Log.ErrorException(method, exception2);
                    }

                    break;
                case Responsible.ISPI:
                    try
                    {
                        errorText = __Text("20000174805422", paramArray);
                    }
                    catch (Exception exception)
                    {
                        Log.ErrorException(method, exception);
                    }

                    break;
                default:
                    throw new ArgumentException("Parametervalue is not supported.", "responsible");
            }

            if (errorText == null || string.IsNullOrEmpty(errorText.TextContent.PlainText))
            {
                Log.Error(method, "Text couldn't be retrieved.");
                Model.InfoText = eventCode;
            }
            else
            {
                IList<LocalizedText> textForUI = ((TextContent)errorText.TextContent).GetTextForUI(logic.Lang);
                Model.InfoText = textForUI[0].TextItem;
            }
        }

        private void AddMessageToFasta(int elementNumber, string messageText, string answer, string methodName)
        {
            if (fasta != null)
            {
                IAction<IUiDialog> action = fasta.CreateAndAddUiDialogFromServiceProgram("IMIB_PLUGIN", methodName);
                action.StartTime = startTime;
                action.SpecialAction.Display = false;
                List<LocalizedText> messageTextList = new List<LocalizedText>(logic.Lang.Select((string x) => new LocalizedText(messageText, x)));
                action.SpecialAction.CreateAndAddMessageText(messageTextList);
                List<LocalizedText> answerTextList = new List<LocalizedText>(logic.Lang.Select((string x) => new LocalizedText(answer, x)));
                action.SpecialAction.AddAnswer(answerTextList, null);
            }
            else
            {
                Log.Error(Log.CurrentMethod(), "No FASTA available.");
            }
        }

        private IDeviceGeneric GetDevice()
        {
            string method = Log.CurrentMethod();
            if (logic == null)
            {
                Log.Error(method, "Logic is null.");
                throw new ImibException("Logic is null.", null, "ISTA_SD_APPLICATIONEXCEPTION");
            }

            if (MeasurementLauncher == null)
            {
                Log.Error(method, "MeasurementLauncher is null.");
                throw new ImibException("MeasurementLauncher is null.", null, "ISTA_SD_APPLICATIONEXCEPTION");
            }

            IDeviceImib deviceImib = MeasurementLauncher?.ReserveMeasurementDevice();
            if (deviceImib == null)
            {
                Log.Error(method, "No IMIB available or no connection to IMIB established.");
                throw new ImibException("No IMIB available or no connection to IMIB established.", null, "ISTA_SD_APPLICATIONEXCEPTION");
            }

            if (deviceImib.VirtualDevice == null)
            {
                Log.Error(method, "No virtual device available.");
                throw new ImibException("No virtual device available.", null, "ISTA_SD_APPLICATIONEXCEPTION");
            }

            return deviceImib.VirtualDevice;
        }

        private string CallMethod(Func<ParameterContainer, string> function, ParameterContainer outParam)
        {
            string empty = string.Empty;
            try
            {
                return function(outParam);
            }
            catch (ImibException ex)
            {
                outParam.setParameter("Status", false);
                outParam.setParameter("Fehlergrund", ex.ScpiErrorMessage);
                outParam.setParameter("Wert", null);
                CreateText(ex.ScpiErrorMessage, Responsible.ISPI);
                return $"Status: {false}, ScpiErrorMessage: {ex.ScpiErrorMessage}, Errormessage: {ex.Message} ";
            }
            catch (Exception ex2)
            {
                outParam.setParameter("Status", false);
                outParam.setParameter("Fehlergrund", ex2.Message);
                outParam.setParameter("Wert", null);
                CreateText("MT_UNKNOWN_EXCEPTION", Responsible.ISPI);
                return string.Format("Status: {0}, ScpiErrorMessage: {1}, Errormessage: {2} ", false, "MT_UNKNOWN_EXCEPTION", ex2.Message);
            }
        }

        private bool CheckAmountOfParameter(ParameterContainer inParam, ParameterContainer outParam, IEnumerable<string> namesOfNeededParameter, string methodName)
        {
            bool result = true;
            if (!namesOfNeededParameter.All((string x) => inParam.Parameter.Keys.Contains(x)))
            {
                CreateText("ISTA_SD_MISSINGINPARAMETER", Responsible.DFDB);
                Log.Error(Log.CurrentMethod(), "{0}: In parameter '{1}' not availbale.", methodName, namesOfNeededParameter);
                outParam.setParameter("Status", false);
                outParam.setParameter("Fehlergrund", null);
                result = false;
            }

            return result;
        }

        private bool CheckInParameter(ParameterContainer inParam, ParameterContainer outParam, Type type, string parameterName, string methodName)
        {
            string method = Log.CurrentMethod();
            bool flag = true;
            if (inParam.getParameter(parameterName, null) == null)
            {
                CreateText("ISTA_SD_MISSINGINPARAMETER", Responsible.DFDB);
                Log.Error(method, "{0}: In parameter '{1}' not availbale.", methodName, parameterName);
                outParam.setParameter("Status", false);
                outParam.setParameter("Fehlergrund", null);
                flag = false;
            }

            if (flag && !(inParam.getParameter(parameterName).GetType() == type))
            {
                CreateText("ISTA_SD_TYPEMISMATCH", Responsible.DFDB);
                Log.Error(method, "{0}: In parameter '{1}' is not of type string.", methodName, parameterName);
                outParam.setParameter("Status", false);
                outParam.setParameter("Fehlergrund", null);
                flag = false;
            }

            return flag;
        }

        public override void Invoke(string method, ParameterContainer inParam, ParameterContainer outParam, ParameterContainer inoutParam)
        {
            string method2 = Log.CurrentMethod();
            errorText = null;
            Initialize(inParam);
            Log.Info(method2, "Method '{0}' called", method);
            startTime = DateTime.Now;
            if ("Plugin_Command".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new string[2] { "name", "parameters" }, method);
                CheckInParameter(inParam, outParam, typeof(string), "name", method);
                string name = inParam.getParameter("name") as string;
                CheckInParameter(inParam, outParam, typeof(string[]), "parameters", method);
                string[] parameters = inParam.getParameter("parameters") as string[];
                string text = string.Empty;
                if (parameters != null)
                {
                    text = parameters.Aggregate((string sentence, string next) => $"{sentence}, {next}");
                }

                Log.Info(method2, "Parameters: Name: 'name', Wert:'{0}' \n\r Name: 'parameters', Werte: {1}", name, text);
                string answer = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus genericDeviceStatus = GetDevice().Command(name, parameters);
                    outParamLocal.setParameter("Status", genericDeviceStatus.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceStatus.Status.Reason);
                    outParamLocal.setParameter("AnsStatus", genericDeviceStatus.AnswerStatus);
                    return genericDeviceStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, $"Parametername: \"{name}\", Parametervalues: \"{text}\"", answer, method);
            }
            else if ("Plugin_GetProperty".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new string[1] { "name" }, method);
                CheckInParameter(inParam, outParam, typeof(string), "name", method);
                string name2 = inParam.getParameter("name") as string;
                Log.Info(method2, "Parameters: Name: 'name', Wert: \"{0}\".", name2);
                string answer2 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus property = GetDevice().GetProperty(name2);
                    outParamLocal.setParameter("Status", property.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", property.Status.Reason);
                    outParamLocal.setParameter("Wert", property.AnswerStatus);
                    return property.ToString();
                }, outParam);
                AddMessageToFasta(0, $"Parametername: \"{name2}\"", answer2, method);
            }
            else if ("Plugin_GetStatus".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer3 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus statusGeneric = GetDevice().GetStatusGeneric();
                    outParamLocal.setParameter("Status", statusGeneric.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", statusGeneric.Status.Reason);
                    outParamLocal.setParameter("Wert", statusGeneric.AnswerStatus);
                    return statusGeneric.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer3, method);
            }
            else if ("Plugin_Reset".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer4 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus genericDeviceStatus = GetDevice().Reset();
                    outParamLocal.setParameter("Status", genericDeviceStatus.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceStatus.Status.Reason);
                    outParamLocal.setParameter("AnsStatus", genericDeviceStatus.AnswerStatus);
                    return genericDeviceStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer4, method);
            }
            else if ("Plugin_SetProperty".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new string[2] { "name", "value" }, method);
                CheckInParameter(inParam, outParam, typeof(string), "name", method);
                string name3 = inParam.getParameter("name") as string;
                CheckInParameter(inParam, outParam, typeof(string), "value", method);
                string value = inParam.getParameter("value") as string;
                Log.Info(method2, "Parameters: Name: \"name\", Wert: \"{0}\" \n\r Name: \"value\", Werte: {1}", name3, value);
                string answer5 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus genericDeviceStatus = GetDevice().SetProperty(name3, value);
                    outParamLocal.setParameter("Status", genericDeviceStatus.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceStatus.Status.Reason);
                    outParamLocal.setParameter("AnsStatus", genericDeviceStatus.AnswerStatus);
                    return genericDeviceStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, $"Parametername: \"{name3}\", Parametervalue: \"{value}\"", answer5, method);
            }
            else if ("Plugin_Start".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer6 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus genericDeviceStatus = GetDevice().Start();
                    outParamLocal.setParameter("Status", genericDeviceStatus.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceStatus.Status.Reason);
                    outParamLocal.setParameter("AnsStatus", genericDeviceStatus.AnswerStatus);
                    return genericDeviceStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer6, method);
            }
            else if ("Plugin_Stop".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer7 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceStatus genericDeviceStatus = GetDevice().Stop();
                    outParamLocal.setParameter("Status", genericDeviceStatus.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceStatus.Status.Reason);
                    outParamLocal.setParameter("AnsStatus", genericDeviceStatus.AnswerStatus);
                    return genericDeviceStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer7, method);
            }
            else if ("Plugin_Load".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new string[2] { "AssemblyName", "FunctionName" }, method);
                CheckInParameter(inParam, outParam, typeof(string), "AssemblyName", method);
                string name4 = inParam.getParameter("AssemblyName") as string;
                CheckInParameter(inParam, outParam, typeof(string), "FunctionName", method);
                string functionName = inParam.getParameter("FunctionName") as string;
                Log.Info(method2, "Parameters: Name: \"AssemblyName\", Wert: \"{0}\" \n\r Name: \"FunctionName\", Werte: {1}", name4, functionName);
                string answer8 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    ExcecutionStatus excecutionStatus = GetDevice().LoadPluginGeneric(name4, functionName, logic.OperationStartTime);
                    outParam.setParameter("Status", excecutionStatus.Status);
                    outParam.setParameter("Fehlergrund", excecutionStatus.Reason);
                    return excecutionStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer8, method);
            }
            else if ("Plugin_Unload".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer9 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    ExcecutionStatus excecutionStatus = GetDevice().UnloadPlugin();
                    outParam.setParameter("Status", excecutionStatus.Status);
                    outParam.setParameter("Fehlergrund", excecutionStatus.Reason);
                    return excecutionStatus.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer9, method);
            }
            else if ("Plugin_Read".Equals(method))
            {
                CheckAmountOfParameter(inParam, outParam, new List<string>(), method);
                string answer10 = CallMethod((ParameterContainer outParamLocal) =>
                {
                    GenericDeviceReadResult genericDeviceReadResult = GetDevice().Read(KindOfResult.Generic);
                    outParamLocal.setParameter("Status", genericDeviceReadResult.Status.Status);
                    outParamLocal.setParameter("Fehlergrund", genericDeviceReadResult.Status.Reason);
                    double[] parameter = ConvertFrom(genericDeviceReadResult.Values);
                    outParamLocal.setParameter("Werte", parameter);
                    return genericDeviceReadResult.ToString();
                }, outParam);
                AddMessageToFasta(0, "n/a", answer10, method);
            }
            else
            {
                Log.Error(method2, "Method '{0}' not supported.", method);
                CreateText("ISTA_SD_METHODNOTFOUND", Responsible.DFDB);
                outParam.setParameter("Status", false);
            }
        }

        internal double[] ConvertFrom(float[] floatValues)
        {
            double[] array = new double[floatValues.Length];
            try
            {
                array = floatValues.Select((float x) => Convert.ToDouble(Convert.ToDecimal(x, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)).ToArray();
            }
            catch (Exception)
            {
                for (int num = 0; num < floatValues.Length; num++)
                {
                    if (float.IsNaN(floatValues[num]))
                    {
                        array[num] = double.NaN;
                    }
                    else if (floatValues[num] == float.MinValue)
                    {
                        array[num] = double.MinValue;
                    }
                    else if (floatValues[num] == float.MaxValue)
                    {
                        array[num] = double.MaxValue;
                    }
                    else if (float.IsNegativeInfinity(floatValues[num]))
                    {
                        array[num] = double.NegativeInfinity;
                    }
                    else if (float.IsPositiveInfinity(floatValues[num]))
                    {
                        array[num] = double.PositiveInfinity;
                    }
                    else
                    {
                        array[num] = Convert.ToDouble(Convert.ToDecimal(floatValues[num], CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
                    }
                }
            }

            return array;
        }
    }
}